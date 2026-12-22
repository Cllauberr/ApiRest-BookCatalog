# TESTALUME | Arquitetura TO-BE

**Status:** proposta sujeita a aprovação

## Direção

- Monorepo;
- Backend ASP.NET Core em monólito modular;
- Frontend independente em Next.js;
- comunicação REST/JSON/OpenAPI;
- PostgreSQL como banco inicial, conforme ADR-006;
- busca no banco inicialmente;
- microsserviços excluídos neste momento.

## Entrega incremental

O produto será desenvolvido por fases, sem implementar os dez módulos ao mesmo
tempo:

1. Fase 1 — estrutura central, TestCase Library, Error Atlas, SchemaVault,
   pesquisa global básica, relacionamentos, identidade/acesso e moderação.
2. Fase 2 — DataForge, Webhook Atlas e Sandbox Hunter.
3. Fase 3 — BrowserMatrix, Pipeline Recipes, A11y Atlas e Integration Map.

A ordem será reavaliada após a auditoria técnica e o mapeamento de dependências.
O MVP inicial será de conhecimento e catalogação; execução de casos, scripts,
pipelines e requisições arbitrárias fica fora do escopo.

## Estrutura Backend

```text
backend/
  src/
    Testalume.API/
    Testalume.Application/
    Testalume.Domain/
    Testalume.Infrastructure/
  tests/
    Testalume.UnitTests/
    Testalume.IntegrationTests/
    Testalume.ArchitectureTests/
```

Estrutura final pode diferir após inventário e revisão da solução atual.

## Estrutura Frontend

```text
frontend/
  src/
    app/
    components/
    modules/
    services/
    hooks/
    types/
    utils/
  tests/
```

## Núcleo compartilhado

### Backend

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

### Módulos tipados

- TestCase Library
- Sandbox Hunter
- Error Atlas
- Webhook Atlas
- DataForge
- BrowserMatrix
- SchemaVault
- Pipeline Recipes
- A11y Atlas
- Integration Map

## Principios

- baixo acoplamento;
- alta coesão;
- núcleo compartilhado com detalhes tipados por módulo;
- uma categoria por recurso, dentro da taxonomia do módulo;
- registro comum de recurso, detalhes tipados 1:1 por módulo e relações com
  FKs para ambos os recursos;
- contratos versionados;
- DTO separado do domínio;
- autorização por recurso;
- validação autoritativa no Backend;
- dados sintéticos em exemplos;
- revisão humana;
- procedência obrigatória;
- extensibilidade por módulo;
- observabilidade;
- testes em todas as camadas.

## Candidato de hospedagem para staging

**Recomendação em avaliação, não decisão de provedor:** começar com Azure
App Service Linux em aplicações separadas para API .NET e Frontend Next.js
(Node.js), Azure Database for PostgreSQL Flexible Server e Azure Key Vault.
Esse conjunto atende os runtimes aprovados, preserva deploy independente e
evita introduzir Kubernetes/AKS, Redis ou object storage sem necessidade
comprovada. O Frontend BFF chama a API por canal servidor-servidor.

- Manter API e Frontend em aplicações distintas. Um App Service Plan
  compartilhado pode reduzir custo inicial de staging, mas acopla CPU, memória
  e escala; comparar com planos separados antes de aprovar.
- Usar PostgreSQL Flexible Server na mesma região das aplicações, TLS e acesso
  privado quando a topologia escolhida permitir. A camada Burstable pode ser
  avaliada para staging de baixa concorrência, não como escolha automática de
  produção.
- Usar Key Vault para segredos e identidade gerenciada quando compatível;
  segredos não entram em variáveis versionadas nem em artefatos de build.
- Manter dados sintéticos e banco separado. Backups automáticos e teste de
  restauração são gate de validação compartilhada; retenção de produção
  depende da política legal aprovada.
- Estimar custo com horas de execução e tier das aplicações, vCore/storage/
  backup/alta disponibilidade do PostgreSQL, tráfego de saída e logs. Criar
  orçamento/alerta antes de provisionar; não há valor mensal recomendado sem
  dimensionamento e teto aprovado.
- A documentação do Flexible Server informa backup padrão de 7 dias,
  configurável até 35 dias, e opção de stop/start temporário. São recursos do
  provedor, não uma política de retenção aprovada; validar restore e custo de
  armazenamento separadamente.
- `Brazil South` é uma região candidata se residência/latência no Brasil for
  requisito. A existência da região não confirma disponibilidade de cada
  serviço/SKU; verificar suporte regional, zonas, rede e preço antes da
  decisão. Nenhum custo mensal é estimado sem dimensionamento e horas de uso.
- Não habilitar alta disponibilidade de produção por padrão no staging. O
  perfil de produção, RPO/RTO, retenção e custo devem ser avaliados depois do
  perfil de carga e dos requisitos legais.

Fontes oficiais consultadas em 18/12/2026:

- [Azure App Service overview](https://learn.microsoft.com/en-us/azure/app-service/overview):
  runtimes .NET/Node.js, deploy e opções de escala.
- [Azure Database for PostgreSQL overview](https://learn.microsoft.com/en-us/azure/postgresql/overview):
  backups, TLS, rede privada, tiers e stop/start; retenção padrão e máxima do
  backup devem ser confirmadas no SKU/região escolhidos.
- [Azure regions list](https://learn.microsoft.com/en-us/azure/reliability/regions-list):
  localização das regiões; disponibilidade de serviço é específica por produto.
- [Azure Key Vault overview](https://learn.microsoft.com/en-us/azure/key-vault/general/overview):
  gestão centralizada de segredos, chaves e certificados.
