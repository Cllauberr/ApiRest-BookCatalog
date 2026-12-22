# TESTALUME | Arquitetura TO-BE

**Versao:** 0.2
**Status:** proposta

## Contexto de containers

```mermaid
flowchart TB
    User[Usuario] --> Frontend[Frontend independente]
    Frontend -->|HTTPS REST JSON OpenAPI| API[TESTALUME API<br/>ASP.NET Core]
    API --> Identity[Identity & Access]
    API --> Application[Application Use Cases]
    API --> Catalog[Catalog Core]
    Application --> Domain[Domain & Module Rules]
    Catalog --> Content[10 Modulos de conhecimento]
    Identity --> Database[(Banco relacional)]
    Domain --> Database
    Catalog --> Database
    Catalog --> ObjectStorage[(Storage de artefatos)]
    Search[Discovery & Search] --> Database
    API --> Search
    API --> Observability[Logs metricas tracing]
    Worker[Worker em segundo plano] --> Search
    Worker --> Moderation[Validacao automatica]
    Worker --> ExternalDocs[Fontes externas autorizadas]
    Worker --> Observability
```

## Separacao dos dez modulos

| Modulo | API | Frontend |
|---|---|---|
| TestCase Library | cadastro, invariantes, passos, versoes e relacoes | biblioteca, editor, pesquisa e detalhes |
| Sandbox Hunter | cadastro e metadados validados | catalogo, filtros, detalhes e links |
| Error Atlas | causas, solucoes, tecnologias e evidencias | pesquisa e exemplos |
| Webhook Atlas | eventos, payloads e semantica | visualizador JSON e exemplos |
| DataForge | regras e geracao de dados sinteticos | configuracao e download |
| BrowserMatrix | evidencias e compatibilidade | matriz e comparacao |
| SchemaVault | schemas, validacao e metadados | editor e visualizador |
| Pipeline Recipes | templates e configuracao segura | exemplos, filtros e download |
| A11y Atlas | criterios e recomendacoes | biblioteca WCAG e exemplos |
| Integration Map | integracoes e relacionamentos | mapa visual e navegacao |

## Fluxo de pesquisa

```mermaid
sequenceDiagram
    actor User as Usuario
    participant FE as Frontend
    participant API as Backend API
    participant Search as Search Service
    participant DB as Banco de dados

    User->>FE: Informa filtros e termo
    FE->>API: GET /resources?... Comunicacao REST
    API->>API: Valida parametros e autorizacao
    API->>Search: Executa pesquisa unificada
    Search->>DB: Consulta registros elegiveis
    DB-->>Search: Recursos e metadados
    Search-->>API: Resultado paginado
    API-->>FE: 200 OK com contratos DTO
    FE-->>User: Exibe cards, filtros e paginacao
```

## Fluxo de contribuicao

```mermaid
sequenceDiagram
    actor Contributor as Contribuidor
    participant FE as Frontend
    participant API as Backend API
    participant App as Application
    participant DB as Banco de dados
    actor Reviewer as Revisor

    Contributor->>FE: Envia rascunho
    FE->>API: POST /contributions
    API->>API: Autentica autoriza e valida entrada
    API->>App: CreateContribution(command)
    App->>DB: Persiste rascunho
    DB-->>App: ContributionId
    App-->>API: Resultado
    API-->>FE: 201 Created
    Reviewer->>FE: Consulta fila de revisao
    FE->>API: GET /moderation/contributions
    API->>App: Lista pendencias
    App->>DB: Carrega versoes evidencias e status
    DB-->>App: Dados de revisao
    App-->>API: ReviewPackage
    API-->>FE: 200 OK
    Reviewer->>FE: Aprova ou solicita alteracao
    FE->>API: POST /moderation/contributions/{id}/decision
    API->>App: ReviewContribution(command)
    App->>DB: Registra decisao e cria versao
    DB-->>App: Publicado ou devolvido
    App-->>API: Resultado
    API-->>FE: 200 OK
```

## Fronteiras a validar

Nao presume tecnologia final para:

- framework Frontend;
- banco relacional;
- autenticacao local ou externa;
- search dedicado;
- cache;
- armazenamento de artefatos;
- worker;
- deploy;
- observabilidade.

Essas decisoes serao fechadas somente apos o inventario read-only e aprovadas por ADR.

## Recomendacoes provisionais registradas

- .NET: manter .NET 10 durante o MVP; reavaliar .NET 11 antes do staging, com validação coordenada de SDK e dependências;
- OpenAPI: fechar a versao suportada pelo runtime aprovado e pelo gerador efetivamente utilizado;
- Frontend: avaliar o projeto atual para reaproveitamento de React e TypeScript;
- Frontend alvo: Next.js com App Router, Tailwind CSS e Playwright, sujeito a confirmacao no inventario;
- banco: nao substituir persistencia existente sem demonstrar necessidade;
- busca: comecar no banco relacional no MVP, com indice dedicado apenas se indicadores do produto justificarem;
- arquivos: object storage somente para artefatos que exigem armazenamento dedicado;

## Estrutura prevista do monorepo

```text
testalume/
├── frontend/
│   ├── src/
│   ├── public/
│   └── tests/
├── backend/
│   ├── src/
│   └── tests/
├── contracts/
│   └── openapi/
├── docs/
│   ├── requirements/
│   ├── architecture/
│   ├── api/
│   ├── frontend/
│   ├── database/
│   ├── security/
│   ├── testing/
│   └── decisions/
└── pipelines/
```

O monorepo representa uma única unidade de versionamento, não uma única aplicação implantada.
