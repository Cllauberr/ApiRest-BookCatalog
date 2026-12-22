"use server";

// O Next valida a origem das Server Actions; com cookie SameSite isso protege contra CSRF.
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";
import { api, id, versionNumber, type ApiResult, type Schemas } from "./api";
import type { FormState } from "./form-state";
import { createSession, destroySession } from "./session";

const MODULE = "test-case-library";

function text(data: FormData, name: string): string {
  return String(data.get(name) ?? "").trim();
}

function optional(data: FormData, name: string): string | undefined {
  return text(data, name) || undefined;
}

function failure(result: Extract<ApiResult<unknown>, { ok: false }>, fallback?: string): FormState {
  const fields = Object.entries(result.problem.errors ?? {})
    .map(([field, messages]) => `${field}: ${messages.join(" ")}`)
    .join(" ");
  const message =
    fallback ??
    {
      400: "Revise os dados informados.",
      401: "Sua sessão expirou ou as credenciais são inválidas.",
      403: "Você não tem permissão para esta operação.",
      404: "Item não encontrado.",
      409: "A operação não é possível no estado atual.",
      412: "O rascunho mudou desde que foi aberto. Recarregue a página.",
      413: "O conteúdo excede o limite de 128 KiB.",
      429: "Muitas tentativas. Aguarde um minuto.",
    }[result.status] ??
    "Não foi possível concluir a operação.";
  return { error: [message, result.problem.detail, fields].filter(Boolean).join(" ") };
}

export async function register(_: FormState, data: FormData): Promise<FormState> {
  const result = await api("/api/v1/identity/registrations", {
    method: "POST",
    anonymous: true,
    body: { email: text(data, "email") },
  });
  return result.ok ? { message: "Se o e-mail puder ser cadastrado, enviamos as instruções." } : failure(result);
}

export async function confirmEmail(_: FormState, data: FormData): Promise<FormState> {
  const result = await api("/api/v1/identity/email-verifications/confirmations", {
    method: "POST",
    anonymous: true,
    body: { token: text(data, "token"), password: String(data.get("password") ?? "") },
  });
  if (!result.ok) return failure(result, "O link é inválido ou expirou, ou a senha tem menos de 12 caracteres.");
  redirect("/login?confirmed=1");
}

export async function login(_: FormState, data: FormData): Promise<FormState> {
  const result = await api<Schemas["SessionTokens"] | Schemas["MfaChallenge"]>("/api/v1/identity/sessions", {
    method: "POST",
    anonymous: true,
    body: { email: text(data, "email"), password: String(data.get("password") ?? "") },
  });
  if (!result.ok) return failure(result, result.status === 401 ? "E-mail ou senha inválidos." : undefined);
  if (result.data.status === "mfaRequired") return { challengeToken: result.data.challengeToken };

  await createSession(result.data);
  redirect(result.data.mfaEnrollmentRequired ? "/account" : "/");
}

export async function completeMfa(_: FormState, data: FormData): Promise<FormState> {
  const challengeToken = text(data, "challengeToken");
  const result = await api<Schemas["SessionTokens"]>("/api/v1/identity/sessions/mfa", {
    method: "POST",
    anonymous: true,
    body: { challengeToken, code: text(data, "code"), method: text(data, "method") },
  });
  // O desafio vale uma única tentativa.
  if (!result.ok) {
    return { ...failure(result, "Código inválido. Entre novamente com e-mail e senha."), challengeToken };
  }

  await createSession(result.data);
  redirect("/");
}

export async function logout(): Promise<void> {
  await api("/api/v1/identity/sessions/current", { method: "DELETE" });
  await destroySession();
  redirect("/");
}

export async function requestPasswordReset(_: FormState, data: FormData): Promise<FormState> {
  const result = await api("/api/v1/identity/password-resets", {
    method: "POST",
    anonymous: true,
    body: { email: text(data, "email") },
  });
  return result.ok ? { message: "Se houver uma conta com este e-mail, enviamos as instruções." } : failure(result);
}

export async function resetPassword(_: FormState, data: FormData): Promise<FormState> {
  const result = await api("/api/v1/identity/password-resets/confirmations", {
    method: "POST",
    anonymous: true,
    body: { token: text(data, "token"), newPassword: String(data.get("password") ?? "") },
  });
  if (!result.ok) return failure(result, "O link é inválido ou expirou, ou a senha tem menos de 12 caracteres.");
  redirect("/login?reset=1");
}

export async function totp(state: FormState, data: FormData): Promise<FormState> {
  const code = text(data, "code");
  if (!code) {
    const started = await api<Schemas["TotpEnrollmentResponse"]>("/api/v1/identity/me/mfa/totp", { method: "POST" });
    return started.ok ? started.data : failure(started, "Entre novamente antes de ativar o segundo fator.");
  }

  const result = await api<Schemas["RecoveryCodesResponse"]>("/api/v1/identity/me/mfa/totp/confirmations", {
    method: "POST",
    body: { code },
  });
  return result.ok ? { recoveryCodes: result.data.recoveryCodes } : { ...state, ...failure(result, "Código inválido.") };
}

function content(data: FormData) {
  const actions = data.getAll("action").map(String);
  const results = data.getAll("expectedResult").map(String);
  const urls = data.getAll("sourceUrl").map(String);
  const source = (name: string, index: number) => String(data.getAll(name)[index] ?? "").trim() || undefined;

  return {
    title: text(data, "title"),
    summary: optional(data, "summary"),
    language: text(data, "language"),
    changeSummary: optional(data, "changeSummary"),
    origin: text(data, "origin"),
    aiAssisted: data.get("aiAssisted") === "on",
    details: {
      kind: "test-case",
      priority: text(data, "priority"),
      preconditions: text(data, "preconditions")
        .split("\n")
        .map((line) => line.trim())
        .filter(Boolean),
      steps: actions.map((action, index) => ({ order: index + 1, action, expectedResult: results[index] ?? "" })),
    },
    sources: urls
      .map((url, index) => ({
        url: url.trim(),
        title: source("sourceTitle", index) ?? "",
        publisher: source("sourcePublisher", index),
        author: source("sourceAuthor", index),
        accessedAt: source("sourceAccessedAt", index) ?? new Date().toISOString(),
        sourceVersion: source("sourceVersion", index),
        license: source("sourceLicense", index),
      }))
      .filter((item) => item.url || item.title),
  };
}

export async function createResource(_: FormState, data: FormData): Promise<FormState> {
  const result = await api<Schemas["VersionResponse"]>("/api/v1/resources", {
    method: "POST",
    body: { moduleKey: MODULE, categoryId: text(data, "categoryId"), initialVersion: content(data) },
  });
  if (!result.ok) return failure(result);
  redirect(`/author/${result.data.resourceId}/${result.data.versionNumber}`);
}

export async function saveDraft(_: FormState, data: FormData): Promise<FormState> {
  const path = `/api/v1/resources/${id(data.get("resourceId"))}/versions/${versionNumber(data.get("versionNumber"))}`;
  const result = await api(path, { method: "PUT", ifMatch: text(data, "etag"), body: content(data) });
  if (!result.ok) return failure(result);
  revalidatePath("/author", "layout");
  return { message: "Rascunho salvo." };
}

export async function submitDraft(_: FormState, data: FormData): Promise<FormState> {
  const path = `/api/v1/resources/${id(data.get("resourceId"))}/versions/${versionNumber(data.get("versionNumber"))}`;
  const result = await api(`${path}/submissions`, { method: "POST", ifMatch: text(data, "etag") });
  if (!result.ok) return failure(result);
  revalidatePath("/author", "layout");
  return { message: "Versão enviada para revisão." };
}

export async function newVersion(_: FormState, data: FormData): Promise<FormState> {
  const resource = `/api/v1/resources/${id(data.get("resourceId"))}`;
  const base = await api<Schemas["VersionResponse"]>(`${resource}/versions/${versionNumber(data.get("versionNumber"))}`);
  if (!base.ok) return failure(base);
  const result = await api<Schemas["VersionResponse"]>(`${resource}/versions`, { method: "POST", body: base.data.content });
  if (!result.ok) return failure(result);
  redirect(`/author/${result.data.resourceId}/${result.data.versionNumber}`);
}

export async function decide(_: FormState, data: FormData): Promise<FormState> {
  const submission = `/api/v1/moderation/submissions/${id(data.get("submissionId"))}`;
  const comment = optional(data, "comment");
  const decision = text(data, "decision");
  const result = await api(
    `${submission}/${decision === "approve" ? "approve" : decision === "reject" ? "reject" : "request-changes"}`,
    {
      method: "POST",
      body: decision === "reject" ? { justification: comment ?? "" } : { comment },
    },
  );
  if (!result.ok) return failure(result);
  redirect("/review?decided=1");
}

export async function appeal(_: FormState, data: FormData): Promise<FormState> {
  const submissionId = text(data, "submissionId");
  const path = submissionId
    ? `/api/v1/moderation/submissions/${id(submissionId)}/appeals`
    : `/api/v1/resources/${id(data.get("resourceId"))}/appeals`;
  const result = await api(path, { method: "POST", body: { justification: text(data, "justification") } });
  if (!result.ok) return failure(result);
  revalidatePath("/author", "layout");
  return { message: "Apelação registrada." };
}

export async function decideAppeal(_: FormState, data: FormData): Promise<FormState> {
  const result = await api(`/api/v1/moderation/appeals/${id(data.get("appealId"))}/decision`, {
    method: "POST",
    body: { decision: text(data, "decision"), reason: text(data, "reason") },
  });
  if (!result.ok) return failure(result);
  revalidatePath("/review", "layout");
  return { message: "Apelação decidida." };
}

export async function changeAvailability(_: FormState, data: FormData): Promise<FormState> {
  const resource = `/api/v1/resources/${id(data.get("resourceId"))}`;
  const justification = text(data, "justification");
  const operation = text(data, "operation");
  const result =
    operation === "block"
      ? await api(`${resource}/emergency-block`, {
          method: "PUT",
          body: { justification, incidentReference: text(data, "incidentReference") },
        })
      : await api(`${resource}/archive`, { method: "POST", body: { justification } });
  if (!result.ok) return failure(result);
  redirect("/?removed=1");
}

export async function saveCategory(_: FormState, data: FormData): Promise<FormState> {
  const categoryId = text(data, "categoryId");
  const path = `/api/v1/taxonomies/${MODULE}/categories${categoryId ? `/${id(categoryId)}` : ""}`;
  const result = await api(path, {
    method: categoryId ? "PUT" : "POST",
    body: {
      name: text(data, "name"),
      slug: text(data, "slug"),
      parentCategoryId: optional(data, "parentCategoryId"),
      isPublishable: data.get("isPublishable") === "on",
    },
  });
  if (!result.ok) return failure(result);
  revalidatePath("/admin/categories");
  return { message: "Categoria salva." };
}
