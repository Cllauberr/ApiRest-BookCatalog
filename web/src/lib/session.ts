import "server-only";
import { randomBytes } from "node:crypto";
import { cookies } from "next/headers";
import type { components } from "./api-types";

export const API_URL = process.env.API_URL ?? "http://localhost:5000";

type Tokens = components["schemas"]["SessionTokens"];

type Session = {
  accessToken: string;
  accessExpiresAt: number;
  refreshToken: string;
  expiresAt: number;
  refreshing?: Promise<boolean>;
};

const COOKIE = "testalume_session";
const globals = globalThis as typeof globalThis & { testalumeSessions?: Map<string, Session> };
// Memória de um único processo: basta para desenvolvimento. Antes do staging, usar um armazenamento compartilhado.
const sessions = (globals.testalumeSessions ??= new Map<string, Session>());

function toSession(tokens: Tokens): Session {
  return {
    accessToken: tokens.accessToken,
    accessExpiresAt: Date.parse(tokens.accessTokenExpiresAt),
    refreshToken: tokens.refreshToken,
    expiresAt: Date.parse(tokens.refreshTokenExpiresAt),
  };
}

export async function createSession(tokens: Tokens): Promise<void> {
  const store = await cookies();
  const previous = store.get(COOKIE)?.value;
  if (previous) sessions.delete(previous);

  for (const [key, session] of sessions) {
    if (session.expiresAt <= Date.now()) sessions.delete(key);
  }

  const id = randomBytes(32).toString("base64url");
  sessions.set(id, toSession(tokens));
  store.set(COOKIE, id, {
    httpOnly: true,
    secure: true,
    sameSite: "lax",
    path: "/",
    expires: new Date(tokens.refreshTokenExpiresAt),
  });
}

export async function destroySession(): Promise<void> {
  const store = await cookies();
  const id = store.get(COOKIE)?.value;
  if (id) sessions.delete(id);
  store.delete(COOKIE);
}

// Requisições paralelas compartilham a mesma renovação: reutilizar um refresh token revoga a sessão.
async function refresh(id: string, session: Session): Promise<boolean> {
  const response = await fetch(`${API_URL}/api/v1/identity/sessions/current/refresh`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ refreshToken: session.refreshToken }),
    cache: "no-store",
  });
  if (!response.ok) {
    if (response.status === 401) sessions.delete(id);
    return false;
  }

  Object.assign(session, toSession((await response.json()) as Tokens));
  return true;
}

export async function accessToken(): Promise<string | null> {
  const id = (await cookies()).get(COOKIE)?.value;
  const session = id ? sessions.get(id) : undefined;
  if (!id || !session || session.expiresAt <= Date.now()) return null;

  if (session.accessExpiresAt - 30_000 <= Date.now()) {
    session.refreshing ??= refresh(id, session).finally(() => {
      session.refreshing = undefined;
    });
    if (!(await session.refreshing)) return null;
  }

  return session.accessToken;
}
