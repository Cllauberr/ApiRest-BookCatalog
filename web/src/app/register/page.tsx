import { ActionForm } from "@/components/action-form";
import { register } from "@/lib/actions";

export const metadata = { title: "Criar conta" };

export default function RegisterPage() {
  return (
    <>
      <h1>Criar conta</h1>
      <ActionForm action={register} submit="Enviar instruções">
        <label>
          E-mail
          <input name="email" type="email" autoComplete="email" required maxLength={254} />
        </label>
        <p className="muted">Você definirá a senha ao abrir o link recebido.</p>
      </ActionForm>
    </>
  );
}
