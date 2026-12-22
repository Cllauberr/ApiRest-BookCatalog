"use client";

import { useState } from "react";
import type { components } from "@/lib/api-types";

type Content = components["schemas"]["VersionContent"];
type Step = { key: number; action: string; expectedResult: string };

export function ContentFields({ content }: { content?: Content }) {
  const [steps, setSteps] = useState<Step[]>(
    content?.details.steps.map((step, index) => ({ key: index, action: step.action, expectedResult: step.expectedResult })) ?? [
      { key: 0, action: "", expectedResult: "" },
    ],
  );
  const [sources, setSources] = useState(() => (content?.sources ?? []).map((source, key) => ({ key, ...source })));
  const nextKey = (items: { key: number }[]) => Math.max(-1, ...items.map((item) => item.key)) + 1;

  return (
    <>
      <label>
        Título
        <input name="title" maxLength={200} required defaultValue={content?.title} />
      </label>
      <label>
        Resumo
        <textarea name="summary" maxLength={2000} defaultValue={content?.summary} />
      </label>
      <div className="row">
        <label>
          Idioma
          <select name="language" defaultValue={content?.language ?? "pt-BR"}>
            <option value="pt-BR">Português</option>
            <option value="en-US">English</option>
          </select>
        </label>
        <label>
          Prioridade
          <select name="priority" defaultValue={content?.details.priority ?? "P2"}>
            <option value="P0">P0 — bloqueador</option>
            <option value="P1">P1 — alta</option>
            <option value="P2">P2 — normal</option>
            <option value="P3">P3 — baixa</option>
          </select>
        </label>
        <label>
          Origem
          <select name="origin" defaultValue={content?.origin ?? "Original"}>
            <option value="Original">Original</option>
            <option value="External">Externa (exige fonte)</option>
          </select>
        </label>
      </div>
      <label className="check">
        <input type="checkbox" name="aiAssisted" defaultChecked={content?.aiAssisted} />
        Conteúdo assistido por IA
      </label>
      <label>
        Pré-condições (uma por linha)
        <textarea name="preconditions" defaultValue={content?.details.preconditions?.join("\n")} />
      </label>

      <fieldset className="stack">
        <legend>Passos</legend>
        {steps.map((step, index) => (
          <div className="row" key={step.key}>
            <label>
              Ação {index + 1}
              <input name="action" maxLength={2000} required defaultValue={step.action} />
            </label>
            <label>
              Resultado esperado {index + 1}
              <input name="expectedResult" maxLength={2000} required defaultValue={step.expectedResult} />
            </label>
            {steps.length > 1 && (
              <button type="button" className="button secondary" onClick={() => setSteps(steps.filter((s) => s.key !== step.key))}>
                Remover passo {index + 1}
              </button>
            )}
          </div>
        ))}
        <button type="button" className="button secondary" onClick={() => setSteps([...steps, { key: nextKey(steps), action: "", expectedResult: "" }])}>
          Adicionar passo
        </button>
      </fieldset>

      <fieldset className="stack">
        <legend>Fontes</legend>
        {sources.map((source, index) => (
          <div className="row" key={source.key}>
            <label>
              URL da fonte {index + 1}
              <input name="sourceUrl" type="url" required defaultValue={source.url} />
            </label>
            <label>
              Título da fonte {index + 1}
              <input name="sourceTitle" required maxLength={200} defaultValue={source.title} />
            </label>
            <label>
              Licença
              <input name="sourceLicense" maxLength={200} defaultValue={source.license} />
            </label>
            <input type="hidden" name="sourcePublisher" value={source.publisher ?? ""} />
            <input type="hidden" name="sourceAuthor" value={source.author ?? ""} />
            <input type="hidden" name="sourceVersion" value={source.sourceVersion ?? ""} />
            <input type="hidden" name="sourceAccessedAt" value={source.accessedAt ?? ""} />
            <button type="button" className="button secondary" onClick={() => setSources(sources.filter((s) => s.key !== source.key))}>
              Remover fonte {index + 1}
            </button>
          </div>
        ))}
        <button type="button" className="button secondary" onClick={() => setSources([...sources, { key: nextKey(sources), url: "", title: "", accessedAt: "" }])}>
          Adicionar fonte
        </button>
      </fieldset>

      <label>
        Resumo da alteração
        <input name="changeSummary" maxLength={500} defaultValue={content?.changeSummary} />
      </label>
    </>
  );
}
