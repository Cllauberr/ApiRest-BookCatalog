import Link from "next/link";
import { LoginForm } from "@/components/identity-forms";

export const metadata = { title: "Entrar" };

export default async function LoginPage({ searchParams }: PageProps<"/login">) {
  const params = await searchParams;
  return (
    <>
      <h1>Entrar</h1>
      {params.confirmed && <p role="status" className="notice">Conta confirmada. Entre com sua senha.</p>}
      {params.reset && <p role="status" className="notice">Senha alterada. Entre novamente.</p>}
      <LoginForm />
      <Link href="/forgot-password">Esqueci a senha</Link>
    </>
  );
}
