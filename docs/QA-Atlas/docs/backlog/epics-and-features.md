# TESTALUME | Backlog inicial da Fase 0

**Status:** proposta de épicos, sem implementação

## Fases de entrega

### Fase 1 — MVP

- estrutura central da plataforma;
- TestCase Library, Error Atlas e SchemaVault;
- pesquisa global básica e relacionamentos entre recursos;
- autenticação e controle de acesso;
- painel administrativo e moderação.

### Fase 2

- DataForge;
- Webhook Atlas;
- Sandbox Hunter.

### Fase 3

- BrowserMatrix;
- Pipeline Recipes;
- A11y Atlas;
- Integration Map.

A ordem deverá ser revisada após a auditoria técnica e a análise das
dependências. A visão dos dez módulos não implica desenvolvimento simultâneo.
O MVP será prioritariamente uma plataforma de conhecimento: não executará
casos de teste, scripts, pipelines nem requisições externas arbitrárias.

## Epic 1: fundação técnica

- monorepo aprovado;
- Backend estruturado;
- Frontend modernizado ou reaproveitado;
- banco aprovado;
- OpenAPI;
- CI/CD;
- observabilidade;
- segurança básica.

## Epic 2: identidade e taxonomia

- usuários;
- papéis;
- autorização;
- categorias;
- tags;
- tecnologias;
- provedores.

## Epic 3: núcleo de catálogo

- `CatalogResource`;
- metadados comuns;
- estado editorial;
- visibilidade;
- versionamento;
- relações;
- evidências;
- fontes.

## Epic 4: TestCase Library

- casos de teste;
- pré-condições;
- passos;
- resultados esperados;
- prioridades;
- relações.

## Epic 5: Error Atlas

- erros;
- causas;
- diagnósticos;
- soluções;
- tecnologias;
- evidências.

## Epic 6: SchemaVault

- schemas;
- OpenAPI;
- JSON Schema;
- AsyncAPI;
- exemplos válidos e inválidos;
- validação.

## Epic 7: moderacao

- fila;
- decisão;
- revisão;
- comentário;
- publicação;
- histórico.

## Epic 8: descoberta

- pesquisa global;
- filtros;
- taxonomia;
- páginas públicas;
- SEO;
- favoritos e coleções.

## Epic 9: expansão

- Sandbox Hunter;
- Webhook Atlas;
- DataForge;
- BrowserMatrix;
- Pipeline Recipes;
- A11y Atlas;
- Integration Map.
