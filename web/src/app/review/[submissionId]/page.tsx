import { ActionForm } from "@/components/action-form";
import { ContentView } from "@/components/content-view";
import { decide } from "@/lib/actions";
import { id, load, type Schemas } from "@/lib/api";

const DECISIONS = [
  { value: "approve", submit: "Aprovar e publicar", label: "Comentário (opcional)", required: false, variant: "button" },
  { value: "request-changes", submit: "Solicitar alterações", label: "O que precisa mudar", required: true, variant: "button secondary" },
  { value: "reject", submit: "Rejeitar", label: "Justificativa da rejeição", required: true, variant: "button danger" },
] as const;

export default async function SubmissionPage({ params }: PageProps<"/review/[submissionId]">) {
  const submissionId = id((await params).submissionId);
  const { data } = await load<Schemas["ModerationSubmissionResponse"]>(`/api/v1/moderation/submissions/${submissionId}`);

  return (
    <>
      <h1>{data.content.title}</h1>
      <p className="muted">
        Versão {data.versionNumber} · {data.versionStatus} · {data.content.origin}
        {data.content.aiAssisted && " · assistido por IA"}
      </p>
      {data.content.summary && <p>{data.content.summary}</p>}
      <ContentView details={data.content.details} sources={data.content.sources} />
      {data.canDecide ? (
        DECISIONS.map((decision) => (
          <section key={decision.value} className="card">
            <ActionForm action={decide} submit={decision.submit} variant={decision.variant}>
              <input type="hidden" name="submissionId" value={submissionId} />
              <input type="hidden" name="decision" value={decision.value} />
              <label>
                {decision.label}
                <textarea name="comment" required={decision.required} maxLength={2000} />
              </label>
            </ActionForm>
          </section>
        ))
      ) : (
        <p className="alert">Você não pode decidir esta submissão: falta permissão, há conflito de autoria ou ela já foi decidida.</p>
      )}
    </>
  );
}
