# QA Atlas | Pacote de documentação v0.2

> Referência histórica importada da versão separada. A configuração e o estado
> atuais estão no [README do projeto](../../README.md). As afirmações de
> aprovação neste pacote não substituem uma aprovação explícita.

**Versao:** 0.2
**Data:** 17 de dezembro de 2026
**Status:** proposta arquitetural para discovery e validacao

# TESTALUME

**QUALITY ENGINEERING KNOWLEDGE HUB**

**Illuminate software quality.**
Discover. Connect. Validate. Reuse.

`TESTALUME` é o nome provisório adotado para a marca do produto nesta versão.
O nome permanece sujeito à pesquisa de marca no INPI, verificação de domínios e disponibilidade de identidade digital.
Até a aprovação, `QA Atlas` continua sendo usado como nome técnico e histórico da documentação.

Esta versao formaliza a separacao do QA Atlas em duas aplicacoes independentes dentro de um mesmo produto e repositório inicialmente:

- Frontend: interface web, navegacao, formularios, visualizacao e tratamento de estados de UX.
- Backend: API ASP.NET Core, regras de negocio, autenticacao, autorizacao, validacao, persistencia e processamento.

A documentacao v0.1 permanece como referencia historica. A implementacao nao esta autorizada por este pacote.

## Reconciliacao da mensageria v0.1

A entrega de produto descrita na versao 0.1 permanece valida como plano editorial e tecnico:

- MVP priorizado: TestCase Library, Error Atlas e SchemaVault;
- segunda fase: DataForge, Webhook Atlas e Sandbox Hunter;
- terceira fase: BrowserMatrix, Pipeline Recipes, A11y Atlas e Integration Map;
- arquitetura inicial: monolito modular, com separacao logica Domain, Application, Infrastructure e API;
- persistencia inicial: banco relacional, sujeito ao inventario;
- busca inicial: banco relacional, sujeito a necessidade observada;
- frontend: tecnologia a definir somente apos inventario;

A separacao em Backend e Frontend foi formalizada posteriormente na v0.2. Ela nao substitui a estrutura modular planejada: o monolito modular sera implementado no Backend, enquanto o Frontend tera modulos correspondentes sem duplicar regras de dominio.

## Documentos

- `ADR-001-Separacao-Backend-Frontend.md`
- `Arquitetura-TO-BE.md`
- `Contrato-REST-OpenAPI.md`
- `Design-System-Frontend.md`
- `ADR-002-Stack-Frontend.md`
- `ADR-003-Identidade-Testalume.md`
- `ADR-004-Monorepo-Aplicacoes-Independentes.md`
- `ADR-005-Runtime-Backend.md`
- `ADR-006-Persistencia-PostgreSQL.md`
- `ADR-007-Frontend-NextJS.md`
- `ADR-008-Nucleo-CatalogResource-TestCaseLibrary.md`
- `ADR-009-Politica-Autorizacao.md`
- `docs/architecture/domain-model-proposal.md`
- `docs/security/authorization-model-proposal.md`
- `uml/containers-sequencia.mmd`

## Regra arquitetural

O Frontend nao garante integridade dos dados nem substitui as regras da API.
A API sera a fonte de verdade para invariantes, autorizacao, consistencia, versionamento e persistencia.

## Limite desta versao

Tecnologias especificas do Frontend, banco de dados final, infraestrutura e estrategia de monorepo ainda dependem do inventario do projeto existente.

Os dez modulos permanecem organizados de forma modular dentro da API e em secoes correspondentes no Frontend.

## Stack alvo provisionada

- Frontend: TypeScript;
- biblioteca de interface: React;
- framework: Next.js;
- estilização: Tailwind CSS;
- contratos: OpenAPI;
- testes E2E: Playwright.

A stack alvo será confirmada somente após o inventário do projeto Frontend atual.
O reaproveitamento de React e TypeScript existente poderá reduzir retrabalho.
