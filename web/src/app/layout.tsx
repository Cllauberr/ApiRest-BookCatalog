import type { Metadata } from "next";
import Link from "next/link";
import type { ReactNode } from "react";
import { getMe, hasRole } from "@/lib/api";
import { logout } from "@/lib/actions";
import "./globals.css";

export const metadata: Metadata = {
  title: { default: "TESTALUME", template: "%s · TESTALUME" },
  description: "Biblioteca de casos de teste revisados.",
};

export default async function RootLayout({ children }: { children: ReactNode }) {
  const me = await getMe();
  return (
    <html lang="pt-BR">
      <body>
        <a href="#conteudo" className="sr-only focus:not-sr-only">Ir para o conteúdo</a>
        <header className="border-b border-slate-200 bg-white">
          <nav aria-label="Principal" className="mx-auto flex max-w-4xl flex-wrap items-center gap-4 p-4">
            <Link href="/" className="font-semibold">TESTALUME</Link>
            {hasRole(me, "Contributor") && <Link href="/author">Minhas contribuições</Link>}
            {hasRole(me, "Reviewer", "EditorialAdmin") && <Link href="/review">Revisão</Link>}
            {hasRole(me, "EditorialAdmin") && <Link href="/admin/categories">Categorias</Link>}
            <span className="flex-1" />
            {me ? (
              <>
                <Link href="/account">{me.email}</Link>
                <form action={logout}>
                  <button type="submit" className="button secondary">Sair</button>
                </form>
              </>
            ) : (
              <>
                <Link href="/login">Entrar</Link>
                <Link href="/register">Criar conta</Link>
              </>
            )}
          </nav>
        </header>
        <main id="conteudo" className="mx-auto flex max-w-4xl flex-col gap-6 p-4">{children}</main>
      </body>
    </html>
  );
}
