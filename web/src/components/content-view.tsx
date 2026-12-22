import type { Schemas } from "@/lib/api";

export function ContentView({
  details,
  sources,
}: {
  details: Schemas["TestCaseDetails"];
  sources?: Schemas["Source"][];
}) {
  return (
    <div className="stack">
      <p className="muted">Prioridade {details.priority}</p>
      {!!details.preconditions?.length && (
        <section>
          <h2>Pré-condições</h2>
          <ul>{details.preconditions.map((item, index) => <li key={index}>{item}</li>)}</ul>
        </section>
      )}
      <section>
        <h2>Passos</h2>
        <ol>
          {details.steps.map((step) => (
            <li key={step.order}>
              <p>{step.action}</p>
              <p className="muted">Esperado: {step.expectedResult}</p>
            </li>
          ))}
        </ol>
      </section>
      {!!sources?.length && (
        <section>
          <h2>Fontes</h2>
          <ul>
            {sources.map((source) => (
              <li key={source.url}>
                {/* A API só aceita http e https. */}
                <a href={source.url} rel="noreferrer noopener" target="_blank">{source.title}</a>
                {source.license && <span className="muted"> — {source.license}</span>}
              </li>
            ))}
          </ul>
        </section>
      )}
    </div>
  );
}
