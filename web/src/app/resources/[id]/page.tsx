import { ActionForm } from "@/components/action-form";
import { ContentView } from "@/components/content-view";
import { changeAvailability } from "@/lib/actions";
import { getMe, hasRole, id, load, type Schemas } from "@/lib/api";

export default async function ResourcePage({ params }: PageProps<"/resources/[id]">) {
  const resourceId = id((await params).id);
  const [{ data }, me] = await Promise.all([
    load<Schemas["ResourceResponse"]>(`/api/v1/resources/${resourceId}`, { anonymous: true }),
    getMe(),
  ]);

  return (
    <article className="stack">
      <h1>{data.version.title}</h1>
      <p className="muted">
        {data.category.name} · versão {data.version.number} · publicada em{" "}
        {new Date(data.version.updatedAt).toLocaleDateString("pt-BR")}
      </p>
      {data.version.summary && <p>{data.version.summary}</p>}
      <ContentView details={data.details} sources={data.sources} />

      {hasRole(me, "EditorialAdmin") && (
        <section className="card">
          <h2>Arquivar</h2>
          <ActionForm action={changeAvailability} submit="Retirar de circulação" variant="button danger">
            <input type="hidden" name="resourceId" value={resourceId} />
            <input type="hidden" name="operation" value="archive" />
            <label>
              Justificativa
              <textarea name="justification" required maxLength={2000} />
            </label>
          </ActionForm>
        </section>
      )}
      {hasRole(me, "PlatformAdmin") && (
        <section className="card">
          <h2>Bloqueio emergencial</h2>
          <ActionForm action={changeAvailability} submit="Bloquear" variant="button danger">
            <input type="hidden" name="resourceId" value={resourceId} />
            <input type="hidden" name="operation" value="block" />
            <label>
              Referência do incidente
              <input name="incidentReference" required maxLength={100} />
            </label>
            <label>
              Justificativa
              <textarea name="justification" required maxLength={2000} />
            </label>
          </ActionForm>
        </section>
      )}
    </article>
  );
}
