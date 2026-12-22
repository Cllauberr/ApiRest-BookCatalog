import { ActionForm } from "@/components/action-form";
import { requestPasswordReset } from "@/lib/actions";

export const metadata = { title: "Recuperar senha" };

export default function ForgotPasswordPage() {
  return (
    <>
      <h1>Recuperar senha</h1>
      <ActionForm action={requestPasswordReset} submit="Enviar instruções">
        <label>
          E-mail
          <input name="email" type="email" autoComplete="email" required maxLength={254} />
        </label>
      </ActionForm>
    </>
  );
}
