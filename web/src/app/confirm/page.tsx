import { ActionForm } from "@/components/action-form";
import { confirmEmail } from "@/lib/actions";

export const metadata = { title: "Confirmar e-mail" };

export default async function ConfirmPage({ searchParams }: PageProps<"/confirm">) {
  const { token } = await searchParams;
  return (
    <>
      <h1>Definir senha</h1>
      <ActionForm action={confirmEmail} submit="Confirmar conta">
        <input type="hidden" name="token" value={typeof token === "string" ? token : ""} />
        <label>
          Senha (mínimo de 12 caracteres)
          <input name="password" type="password" autoComplete="new-password" required minLength={12} maxLength={128} />
        </label>
      </ActionForm>
    </>
  );
}
