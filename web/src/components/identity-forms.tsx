"use client";

import { useActionState } from "react";
import { completeMfa, login, totp } from "@/lib/actions";
import { Feedback, submitKeepingValues } from "./action-form";

export function LoginForm() {
  const [state, action, pending] = useActionState(login, {});
  const [mfaState, mfaAction, mfaPending] = useActionState(completeMfa, {});

  // Um desafio já usado não volta a ser exibido; um novo login gera outro.
  const failed = state.challengeToken === mfaState.challengeToken;

  if (state.challengeToken && !failed) {
    return (
      <form action={mfaAction} onSubmit={submitKeepingValues(mfaAction)} className="stack">
        <input type="hidden" name="challengeToken" value={state.challengeToken} />
        <label>
          Código
          <input name="code" autoComplete="one-time-code" required />
        </label>
        <label>
          Tipo de código
          <select name="method">
            <option value="totp">Aplicativo autenticador</option>
            <option value="recoveryCode">Código de recuperação</option>
          </select>
        </label>
        <Feedback state={mfaState} />
        <button type="submit" className="button" disabled={mfaPending}>Verificar</button>
      </form>
    );
  }

  return (
    <form action={action} onSubmit={submitKeepingValues(action)} className="stack">
      <label>
        E-mail
        <input name="email" type="email" autoComplete="username" required />
      </label>
      <label>
        Senha
        <input name="password" type="password" autoComplete="current-password" required />
      </label>
      <Feedback state={state.challengeToken && failed ? mfaState : state} />
      <button type="submit" className="button" disabled={pending}>Entrar</button>
    </form>
  );
}

export function TotpSetup() {
  const [state, action, pending] = useActionState(totp, {});

  if (state.recoveryCodes) {
    return (
      <div role="status" className="notice">
        <p>Segundo fator ativado. Guarde os códigos de recuperação; eles não serão exibidos de novo.</p>
        <ul aria-label="Códigos de recuperação">
          {state.recoveryCodes.map((code) => <li key={code}><code>{code}</code></li>)}
        </ul>
      </div>
    );
  }

  return (
    <form action={action} onSubmit={submitKeepingValues(action)} className="stack">
      {state.sharedKey && (
        <>
          <p>Cadastre esta chave no aplicativo autenticador e informe o código gerado.</p>
          <p><code data-testid="totp-key">{state.sharedKey}</code></p>
          <label>
            Código
            <input name="code" autoComplete="one-time-code" inputMode="numeric" required />
          </label>
        </>
      )}
      <Feedback state={state} />
      <button type="submit" className="button" disabled={pending}>
        {state.sharedKey ? "Ativar" : "Configurar segundo fator"}
      </button>
    </form>
  );
}
