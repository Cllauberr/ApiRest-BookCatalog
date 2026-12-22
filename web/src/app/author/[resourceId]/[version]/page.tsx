import { ActionForm } from "@/components/action-form";
import { ContentFields } from "@/components/content-fields";
import { ContentView } from "@/components/content-view";
import { newVersion, saveDraft, submitDraft } from "@/lib/actions";
import { id, load, versionNumber, type Schemas } from "@/lib/api";

export default async function VersionPage({ params }: PageProps<"/author/[resourceId]/[version]">) {
  const route = await params;
  const resourceId = id(route.resourceId);
  const number = versionNumber(route.version);
  const { data, etag } = await load<Schemas["VersionResponse"]>(`/api/v1/resources/${resourceId}/versions/${number}`);
  const identifiers = (
    <>
      <input type="hidden" name="resourceId" value={resourceId} />
      <input type="hidden" name="versionNumber" value={number} />
      <input type="hidden" name="etag" value={etag ?? ""} />
    </>
  );

  return (
    <>
      <h1>{data.content.title}</h1>
      <p className="muted">Versão {data.versionNumber} · <span data-testid="status">{data.versionStatus}</span></p>

      {data.reviewFeedback.length > 0 && (
        <section className="card">
          <h2>Retorno da revisão</h2>
          <ul>
            {data.reviewFeedback.map((item) => (
              <li key={item.decidedAt}>{item.decision}{item.comment && `: ${item.comment}`}</li>
            ))}
          </ul>
        </section>
      )}

      {data.versionStatus === "Draft" ? (
        <>
          <ActionForm action={saveDraft} submit="Salvar rascunho">
            {identifiers}
            <ContentFields content={data.content} />
          </ActionForm>
          <section className="card stack">
            <h2>Enviar para revisão</h2>
            <p className="muted">Salve antes de enviar. Depois do envio a versão não pode ser alterada.</p>
            <ActionForm action={submitDraft} submit="Enviar para revisão">{identifiers}</ActionForm>
          </section>
        </>
      ) : (
        <>
          <ContentView details={data.content.details} sources={data.content.sources} />
          {data.versionStatus !== "InReview" && (
            <ActionForm action={newVersion} submit="Criar nova versão" variant="button secondary">{identifiers}</ActionForm>
          )}
        </>
      )}
    </>
  );
}
