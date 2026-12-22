import { redirect } from "next/navigation";
import { TotpSetup } from "@/components/identity-forms";
import { getMe, hasRole } from "@/lib/api";

export const metadata = { title: "Conta" };

export default async function AccountPage() {
  const me = await getMe();
  if (!me) redirect("/login");

  return (
    <>
      <h1>Conta</h1>
      <p>{me.email}</p>
      <section>
        <h2>Papéis</h2>
        <ul>{me.roles.map((item) => <li key={`${item.role}-${item.moduleKey}`}>{item.role}{item.moduleKey && ` — ${item.moduleKey}`}</li>)}</ul>
      </section>
      <section className="card stack">
        <h2>Segundo fator</h2>
        {!me.mfaEnabled && hasRole(me, "EditorialAdmin", "PlatformAdmin") && (
          <p role="alert" className="alert">Sua função exige segundo fator antes de qualquer operação.</p>
        )}
        {me.mfaEnabled ? <p className="muted">Ativado.</p> : <TotpSetup />}
      </section>
    </>
  );
}
