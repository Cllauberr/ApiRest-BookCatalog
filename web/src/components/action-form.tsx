"use client";

import { startTransition, useActionState, type FormEvent, type ReactNode } from "react";
import type { FormAction, FormState } from "@/lib/form-state";

export function Feedback({ state }: { state: FormState }) {
  return (
    <>
      {state.error && <p role="alert" className="alert">{state.error}</p>}
      {state.message && <p role="status" className="notice">{state.message}</p>}
    </>
  );
}

// Envia sem o reset automático de formulários do React, para não perder o que foi digitado em caso de erro.
export function submitKeepingValues(formAction: (data: FormData) => void) {
  return (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    startTransition(() => formAction(data));
  };
}

export function ActionForm({
  action,
  children,
  submit,
  className = "stack",
  variant = "button",
}: {
  action: FormAction;
  children?: ReactNode;
  submit: string;
  className?: string;
  variant?: "button" | "button secondary" | "button danger";
}) {
  const [state, formAction, pending] = useActionState(action, {});
  return (
    <form action={formAction} onSubmit={submitKeepingValues(formAction)} className={className}>
      {children}
      <Feedback state={state} />
      <button type="submit" className={variant} disabled={pending}>
        {submit}
      </button>
    </form>
  );
}
