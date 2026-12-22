# TESTALUME | Dependências do backlog

**Status:** proposta; sequência da Fase 1 pendente de validação após auditoria

## Dependências críticas

1. .NET 10 LTS foi mantido após revisão do .NET 11 STS; atualizar runtime para
   o patch suportado e confirmar SDK/runtime do CI e hosting antes do staging.
2. PostgreSQL foi selecionado como banco inicial; o desenvolvimento permanece
   local e o ambiente de staging deve ser definido antes da validação
   compartilhada.
3. Modelo lógico e contratos aprovados.
4. Conclusão da auditoria e revisão arquitetural.
5. Estrutura do monorepo e pipelines independentes.
6. Estratégia de migração de dados.
7. Plano de homologação, backup e rollback.

Decisões já registradas para o planejamento: PostgreSQL como banco inicial,
identidade local com ASP.NET Core Identity/JWT e monólito modular. A aprovação
dessas direções não substitui a aprovação do schema, dos contratos nem do plano
de implementação.

## Próximos gates documentais

Antes de qualquer código, fechar e aprovar, nesta ordem:

1. **Domínio e API da primeira fatia:** TestCase Library, procedência,
   visibilidade da taxonomia, DTOs/limites, paginação, concorrência, erros e
   matriz endpoint-permissão. A versão 0.6 do contrato é candidata, não
   OpenAPI executável.
2. **Identidade e sessão:** contrato de cadastro/verificação/recuperação,
   MFA, rate limits e decisão sobre BFF, expiração, renovação, revogação e
   armazenamento de sessão.
3. **Privacidade e retenção:** jurisdições, perfil/consentimento, solicitação
   de titulares, retenção de conteúdo/auditoria/logs/backups e exclusão/
   anonimização.
4. **Staging e operação:** provedor, região/custo, secret store, CORS conforme
   topologia, backup/restore, RPO/RTO, rollback e responsáveis.
5. **Aprovação final do plano:** revisar riscos, dependências, aceite e
   sequenciamento; somente após aprovação explícita iniciar implementação.

Os gates 3 e 4 podem ser pesquisados e preparados em paralelo, mas não devem
ser tratados como decididos sem requisitos legais, orçamento e contexto
operacional. Enquanto isso, podem avançar apenas análises e propostas
documentais sem alteração de código, banco, identidade ou infraestrutura.

## Sequenciamento proposto da Fase 1

Esta ordem é uma proposta para revisão após a auditoria; não autoriza codificação.

1. **Pré-requisitos:** concluir auditoria, revisar riscos e dependências,
   aprovar o modelo relacional, identidade/autorização detalhadas, contratos
   OpenAPI, política de dados e estratégia de rollback.
2. **Núcleo da plataforma:** identidade e acesso; registro `CatalogResource`;
   taxonomia; proveniência; versionamento; estados editoriais e moderação.
   Definir também tipos de relação e constraints para recursos registrados.
3. **TestCase Library:** primeiro vertical slice selecionado, dependente do
   núcleo, taxonomia e fluxo de publicação.
4. **SchemaVault:** após Catalog, Provenance e Validation estarem definidos;
   poderá avançar em paralelo com partes da TestCase Library quando esses
   contratos forem aprovados.
5. **Pesquisa e relacionamentos:** iniciar com PostgreSQL e cobrir os recursos
   aprovados de TestCase Library e SchemaVault; adicionar módulos por extensão
   dos contratos e dos índices medidos.
6. **Error Atlas:** após Taxonomy, Provenance/Evidence e a pesquisa global
   básica; integrar suas relações com os recursos já publicados.
7. **Integração da Fase 1:** validar acesso público/autenticado/administrativo,
   moderação, contratos, regressão, acessibilidade e critérios de aceite.

Se a auditoria revelar dependências, riscos ou contratos incompatíveis, a ordem
deve ser revisada antes de abrir tarefas de implementação.

## Dependências dos módulos

- Núcleo de identidade e autorização sustenta autoria, acesso e moderação.
- TestCase Library depende de Catalog, Taxonomy e publicação/moderação.
- Error Atlas depende de Catalog, Taxonomy, Provenance/Evidence e Search.
- SchemaVault depende de Catalog, Provenance, Validation e versionamento.
- Search depende do registro Catalog, da taxonomia e dos campos pesquisáveis
  aprovados por módulo.
- Relationships depende dos identificadores comuns e dos tipos/pares de módulo
  aprovados; referências devem manter FKs válidas.
- Moderation depende de identidade/autorização e versionamento/histórico.
- Favorites e Feedback dependem de identidade e Catalog; suas políticas de
  visibilidade e moderação ainda precisam ser definidas.
- Webhook Atlas depende de SchemaVault e Provenance.
- DataForge depende de SchemaVault e TestCase Library.
- BrowserMatrix depende de Provenance e Taxonomy.
- Sandbox Hunter depende de Provenance e Integration Map.
- Pipeline Recipes depende de SchemaVault e Provenance.
- A11y Atlas depende de Provenance e TestCase Library.
- Integration Map depende de Provenance, Relationships e SchemaVault.
