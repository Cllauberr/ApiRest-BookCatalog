import { ActionForm } from "@/components/action-form";
import { resetPassword } from "@/lib/actions";

export const metadata = { title: "Nova senha" };

export default async function ResetPage({ searchParams }: PageProps<"/reset">) {
  const { token } = await searchParams;
  return (
    <>
      <h1>Nova senha</h1>
      <ActionForm action={resetPassword} submit="Alterar senha">
        <input type="hidden" name="token" value={typeof token === "string" ? token : ""} />
        <label>
          Nova senha (mínimo de 12 caracteres)
          <input name="password" type="password" autoComplete="new-password" required minLength={12} maxLength={128} />
        </label>
      </ActionForm>
    </>
  );
}
