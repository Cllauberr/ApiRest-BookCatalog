import { expect, test, type Page } from "@playwright/test";
import { execFileSync } from "node:child_process";
import { createHmac } from "node:crypto";
import { readdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { apiEnvironment } from "../playwright.config";

const backend = path.resolve(process.cwd(), "..");
const password = "end-to-end-passphrase";
const run = Date.now().toString(36);

function emailToken(email: string): string {
  const directory = apiEnvironment.Testalume__DevelopmentEmailDirectory;
  const message = readdirSync(directory)
    .sort()
    .reverse()
    .map((file) => readFileSync(path.join(directory, file), "utf8"))
    .find((content) => content.startsWith(`to: ${email}\n`));
  return message!.match(/^token: (.+)$/m)![1];
}

function grant(email: string, role: string) {
  execFileSync(
    "dotnet",
    ["bin/Debug/net10.0/api_rest.dll", "admin", "grant-role", email, role, "test-case-library", "e2e"],
    { cwd: backend, env: { ...process.env, ...apiEnvironment }, stdio: "pipe" },
  );
}

function totp(key: string): string {
  const alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
  const bits = [...key].map((c) => alphabet.indexOf(c).toString(2).padStart(5, "0")).join("");
  const secret = Buffer.from(bits.match(/.{8}/g)!.map((byte) => parseInt(byte, 2)));
  const counter = Buffer.alloc(8);
  counter.writeBigUInt64BE(BigInt(Math.floor(Date.now() / 30_000)));
  const hash = createHmac("sha1", secret).update(counter).digest();
  const value = hash.readUInt32BE(hash[hash.length - 1] & 0x0f) & 0x7fffffff;
  return (value % 1_000_000).toString().padStart(6, "0");
}

async function register(page: Page, email: string) {
  await page.goto("/register");
  await page.getByLabel("E-mail").fill(email);
  await page.getByRole("button", { name: "Enviar instruções" }).click();
  await expect(page.getByRole("status")).toBeVisible();

  await page.goto(`/confirm?token=${emailToken(email)}`);
  await page.getByLabel("Senha").fill(password);
  await page.getByRole("button", { name: "Confirmar conta" }).click();
  await expect(page.getByRole("status")).toContainText("Conta confirmada");
}

async function signIn(page: Page, email: string) {
  await page.context().clearCookies();
  await page.goto("/login");
  await page.getByLabel("E-mail").fill(email);
  await page.getByLabel("Senha").fill(password);
  await page.getByRole("button", { name: "Entrar" }).click();
  await expect(page.getByRole("button", { name: "Sair" })).toBeVisible();
}

test("um caso de teste vai do rascunho à leitura pública", async ({ page }) => {
  const [admin, author, reviewer] = ["admin", "author", "reviewer"].map((name) => `${name}-${run}@example.test`);
  const category = `Autenticação ${run}`;
  const title = `Bloqueio após tentativas ${run}`;

  for (const email of [admin, author, reviewer]) await register(page, email);
  grant(admin, "EditorialAdmin");
  grant(author, "Contributor");
  grant(reviewer, "Reviewer");

  await test.step("administrador ativa o segundo fator e cria a categoria", async () => {
    await signIn(page, admin);
    await page.goto("/account");
    await page.getByRole("button", { name: "Configurar segundo fator" }).click();
    const key = await page.getByTestId("totp-key").innerText();
    await page.getByLabel("Código").fill(totp(key));
    await page.getByRole("button", { name: "Ativar" }).click();
    const codes = page.getByRole("list", { name: "Códigos de recuperação" });
    await expect(codes).toBeVisible();
    const recoveryCode = await codes.locator("code").first().innerText();

    // Um código errado invalida o desafio; um novo login precisa oferecer outro.
    async function passwordStep() {
      await page.getByLabel("E-mail").fill(admin);
      await page.getByLabel("Senha").fill(password);
      await page.getByRole("button", { name: "Entrar" }).click();
      await expect(page.getByLabel("Tipo de código")).toBeVisible();
    }

    await page.context().clearCookies();
    await page.goto("/login");
    await passwordStep();
    await page.getByLabel("Código", { exact: true }).fill("000000");
    await page.getByRole("button", { name: "Verificar" }).click();
    await expect(page.getByRole("alert").filter({ hasText: "Código inválido" })).toBeVisible();
    await passwordStep();
    await page.getByLabel("Tipo de código").selectOption("recoveryCode");
    await page.getByLabel("Código", { exact: true }).fill(recoveryCode);
    await page.getByRole("button", { name: "Verificar" }).click();
    await expect(page.getByRole("button", { name: "Sair" })).toBeVisible();

    await page.goto("/admin/categories");
    const form = page.locator("section", { has: page.getByRole("heading", { name: "Nova categoria" }) });
    await form.getByLabel("Nome").fill(category);
    await form.getByLabel("Slug").fill(`auth-${run}`);
    await form.getByRole("button", { name: "Criar categoria" }).click();
    await expect(page.getByRole("heading", { name: category })).toBeVisible();
  });

  await test.step("autor cria e envia o rascunho", async () => {
    await signIn(page, author);
    await page.goto("/author/new");
    await page.getByLabel("Categoria").selectOption({ label: category });
    await page.getByLabel("Título", { exact: true }).fill(title);
    await page.getByLabel("Ação 1").fill("Errar a senha cinco vezes");
    await page.getByLabel("Resultado esperado 1").fill("O acesso fica bloqueado por cinco minutos");
    await page.getByRole("button", { name: "Criar rascunho" }).click();
    await expect(page.getByTestId("status")).toHaveText("Draft");

    // Duas gravações seguidas confirmam que o ETag novo chega ao formulário.
    for (const summary of ["Primeira revisão", "Segunda revisão"]) {
      await page.getByRole("textbox", { name: "Resumo", exact: true }).fill(summary);
      await page.getByRole("button", { name: "Salvar rascunho" }).click();
      await expect(page.getByRole("status")).toContainText("Rascunho salvo");
      await expect(page.getByRole("button", { name: "Salvar rascunho" })).toBeEnabled();
    }

    await page.getByRole("button", { name: "Enviar para revisão" }).click();
    await expect(page.getByTestId("status")).toHaveText("InReview");
  });

  await test.step("revisor aprova", async () => {
    await signIn(page, reviewer);
    await page.goto("/review");
    await page.getByRole("link", { name: title }).click();
    await page.getByRole("button", { name: "Aprovar e publicar" }).click();
    await expect(page.getByRole("status")).toContainText("Decisão registrada");
  });

  await test.step("visitante encontra o caso, sem tokens no navegador", async () => {
    await signIn(page, reviewer);
    const cookies = await page.context().cookies();
    expect(cookies).toHaveLength(1);
    expect(cookies[0]).toMatchObject({ name: "testalume_session", httpOnly: true, sameSite: "Lax" });
    expect(cookies[0].value).not.toContain(".");
    expect(await page.evaluate(() => localStorage.length + sessionStorage.length)).toBe(0);

    await page.context().clearCookies();
    await page.goto("/");
    await page.getByLabel("Pesquisar").fill(run);
    await page.getByRole("button", { name: "Buscar" }).click();
    await page.getByRole("link", { name: title }).click();
    await expect(page.getByText("O acesso fica bloqueado por cinco minutos")).toBeVisible();
    await expect(page.getByRole("heading", { name: "Arquivar" })).toHaveCount(0);
  });
});
