# Contratos

Os contratos OpenAPI da API devem ser armazenados nesta pasta quando definidos.

[`testalume-api-v1.draft.yaml`](testalume-api-v1.draft.yaml) é um rascunho não
aprovado. Para validar:

```powershell
npx.cmd --yes @redocly/cli lint contracts\testalume-api-v1.draft.yaml
```

Não devem ser adicionados manualmente modelos internos da API nem entidades EF Core como contratos públicos.
