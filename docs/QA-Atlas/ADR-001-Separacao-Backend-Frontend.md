# ADR-001: Separacao entre Backend e Frontend

**Status:** proposta
**Data:** 17 de dezembro de 2026

## Contexto

O TESTALUME precisa de uma interface web e de uma API para pesquisa, curadoria, moderacao, relacionamentos, versionamento e persistencia.
A plataforma deve evoluir sem duplicar regras de negocio entre interfaces ou modulos.

## Decisao

Adotar um Backend independente em C# / ASP.NET Core Web API e um Frontend independente comunicando-se por REST/JSON documentado com OpenAPI.

Os projetos serao mantidos no mesmo produto e repositório inicialmente como monorepo.
Cada aplicação será construída, testada e implantada independentemente.

## Responsabilidades do Backend

- Regras de negocio e validacoes;
- autenticacao e autorizacao;
- persistencia;
- pesquisa e filtros;
- taxonomia;
- relacionamentos;
- versionamento e historico;
- fontes e procedencia;
- moderacao e publicacao;
- favoritos e colecoes;
- observabilidade e processamento em segundo plano;
- documentacao OpenAPI.

## Responsabilidades do Frontend

- Layout e navegacao;
- componentes reutilizaveis;
- formularios, filtros e validacoes de UX;
- consulta e exibicao dos recursos;
- visualizacao de JSON e codigo;
- estados de carregamento, sucesso e erro;
- dashboards de usuario e administrador;
- consumo dos contratos da API;
- acessibilidade e responsividade.

Validacoes no Frontend podem melhorar a experiencia, mas nao sao garantia da integridade dos dados.

## Arquitetura de codigo proposta

Backend:

```text
QAAtlas.API
QAAtlas.Application
QAAtlas.Domain
QAAtlas.Infrastructure
```

Frontend:

```text
app/
components/
modules/
services/
tests/
```

## Modulos compartilhados

Backend:

- Identity
- Catalog
- Taxonomy
- Search
- Relationships
- Versioning
- Provenance
- Moderation
- Favorites
- Feedback

Frontend:

- Layout
- Navigation
- Global Search
- Catalog Cards
- Filters
- Resource Details
- Code Viewer
- User Dashboard
- Admin Dashboard

## Consequencias

Positivas:

- separacao clara de responsabilidades;
- contrato unico entre consumidores e persistencia;
- reutilizacao de componentes compartilhados;
- menor acoplamento operacional no MVP;
- caminho consistente para evolucao modular.

Custos e riscos:

- exige versionamento e governanca de contratos;
- exige autenticacao e autorizacao consistentes;
- exige cuidado com CORS, origem confiavel e URLs publicas;
- pode haver retrabalho se o Frontend existente estiver fortemente acoplado ao backend atual;
- um repositório unico nao elimina a necessidade de separar builds e testes.

## Nao decididos

- banco de dados final;
- estrategia de cache;
- indice de busca dedicado;
- storage de artefatos;
- worker distribuido;
- deploy individual ou combinado;
- identidade externa ou local.

## Gate

Esta decisao entra em vigor apenas depois do inventario read-only do Backend e do Frontend existentes e da aprovacao dos documentos AS-IS e TO-BE.
