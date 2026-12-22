# TESTALUME | Modelo lógico relacional da Fase 1

**Status:** aceita como base para refinamento; modelo final e implementação pendentes de aprovação
**Escopo:** núcleo compartilhado e módulos da Fase 1

Este documento transforma as direções registradas no ADR-008 em um modelo
lógico inicial. Tipos SQL, limites, nulabilidade definitiva, índices físicos e
migrations dependem de aprovação do domínio e da conclusão da auditoria.

## Requisitos confirmados

- Um registro compartilhado identifica cada recurso e seu módulo.
- Cada recurso pertence a uma categoria da taxonomia do próprio módulo.
- Conteúdo específico fica em entidades tipadas do módulo; não em uma tabela
  universal com campos opcionais.
- Relações entre recursos usam FKs para recursos existentes.
- Recursos publicados têm procedência/histórico conforme aplicabilidade e
  passam por revisão humana.
- Conteúdo de IA não é publicado automaticamente.
- PostgreSQL é a base inicial, conforme ADR-006.

## Entidades candidatas

| Entidade | Atributos candidatos | Chave e relacionamentos |
|---|---|---|
| `Module` | chave estável, nome de exibição, estado | PK da chave; 1:N com `CatalogResource`, `Category` e possivelmente `Tag` |
| `CatalogResource` | identificador, módulo, categoria, disponibilidade (`Active`, `Archived`, `EmergencyBlocked`), data de criação e data da última atualização | PK do recurso; FK para `Module` e para a categoria do mesmo módulo; 1:N com versões; disponibilidade separada do estado da versão |
| `Category` | identificador, módulo, nome, slug, categoria-pai opcional | PK; FK para `Module`; 1:N com recursos; hierarquia no mesmo módulo |
| `ResourceVersion` | recurso, número da versão, título, slug, resumo/descrição, idioma, estado (`Draft`, `InReview`, `ChangesRequested`, `Rejected`, `Published`), autoria, datas, indicador de assistência por IA e resumo da alteração | PK composta proposta `(ResourceId, VersionNumber)`; FK para `CatalogResource` e identidade; aprovação válida publica imediatamente, versões anteriores permanecem no histórico |
| `TestCaseVersionDetail` | pré-condições, prioridade candidata P0–P3 e outros campos do caso | 1:1 com `ResourceVersion`; schema e enumeração ainda pendentes |
| `TestCaseStep` | posição sequencial, ação e resultado esperado observável | N:1 com `TestCaseVersionDetail`; posição única por versão; validações candidatas no contrato REST |
| `ErrorAtlasVersionDetail` | atributos tipados de erros, diagnósticos e soluções | 1:1 com `ResourceVersion`; definição de campos pendente |
| `SchemaVaultVersionDetail` | formato e atributos tipados de schemas | 1:1 com `ResourceVersion`; definição de campos pendente |
| `Tag` / `ResourceVersionTag` | vocabulário de tags e associação à versão | N:N; escopo e obrigatoriedade das tags pendentes |
| `Source` / `ResourceVersionSource` | URL, provedor/responsável, autor, data de consulta, versão da fonte e licença | N:N com versão; evidências podem exigir entidade própria |
| `ResourceRelationType` | chave, descrição e módulos de origem/destino válidos | Define tipos e pares de módulos permitidos |
| `ResourceRelation` | origem, destino, tipo, autoria e data de criação | FKs de origem e destino para `CatalogResource`; relação navegável nos dois sentidos |
| `ResourceVersionContributor` | versão, usuário contribuinte e tipo de contribuição | N:N entre versão e identidade; distingue autor principal/coautores e registra responsáveis por alterações relevantes; congelado na submissão e base para conflito de interesse |
| `ContributionSubmission` | versão, submitter, data e estado da submissão | N:1 com versão e identidade; submissões preservam versão imutável; correções são nova versão |
| `ReviewEvent` | submissão/versão, revisor, decisão, comentários, estado anterior/novo, data, justificativa | N:1 com submissão e identidade; histórico append-only |
| `EditorialAppeal` | decisão final contestada, solicitante, justificativa, responsável e resultado | Uma apelação por rejeição/retirada; aberta por submitter/coautor; Reviewer/EditorialAdmin independente e sem conflito decide; aceite reabre revisão/restaura recurso sem publicar automaticamente; histórico append-only |
| `AuthorizationRole` | catálogo próprio de papéis explícitos, sem herança implícita | Referenciado por `RolePermission` e `ScopedRoleAssignment`; autorização fora de `AspNetUserRoles` |
| `Permission` / `RolePermission` | catálogo de permissões e vínculo explícito aos papéis próprios, incluindo `review.request-changes`, `review.approve`, `review.reject`, `appeal.decide` e `resource.security.inspect` | N:N; fonte canônica de permissões |
| `ScopedRoleAssignment` | usuário, papel, escopo, concessor, datas, revogação e justificativa | FKs para identidade/papel e, quando aplicável, módulo/recurso; fonte canônica; grants de EditorialAdmin limitam-se aos módulos delegados, com narrowing auditável |
| `ScopedPermissionAssignment` | usuário, permissão, escopo, concessor, datas, revogação e justificativa | Grant individual de permissão, limitado a módulo/recurso; não altera `RolePermission`; inclui grants excepcionais e inspeção de segurança |
| `AdministrativeAuditEvent` | ator, ação, alvo, justificativa e data | FKs para usuário e alvos tipados quando aplicável; append-only, acesso restrito e sem segredos |
| `Favorite` | usuário, recurso e data | FKs para identidade e recurso; associação única por usuário/recurso |
| `Feedback` | usuário, recurso/versão, tipo, conteúdo e data | FKs para identidade e recurso; moderação e retenção pendentes |

A direção selecionada para o MVP é identidade local gerenciada pelo Backend
com ASP.NET Core Identity e JWT; OIDC poderá ser avaliado depois. A matriz de
autorização, o catálogo mínimo e as regras RBAC + escopo por módulo/recurso e
conflito de autoria estão aprovados como base de planejamento e descritos na
[proposta de autorização](../security/authorization-model-proposal.md).
Contratos de conta/sessão e detalhes de integração técnica ainda precisam ser
definidos. Os campos de autoria e revisão devem referenciar essa identidade,
não nomes livres como substituto de identificador.

## Cardinalidades propostas

- Um `Module` possui muitos `CatalogResource`; cada recurso pertence a um
  módulo.
- Um `CatalogResource` possui uma ou mais versões; cada versão pertence a um
  único recurso.
- Cada `CatalogResource` pertence a exatamente uma categoria do mesmo módulo.
- Cada versão de recurso possui um detalhe tipado do módulo correspondente.
  Essa correspondência deverá ser garantida por constraints ou validação
  transacional revisada.
- Uma versão pode ter várias tags e fontes; aplicabilidade e obrigatoriedade
  dependem do módulo.
- Um recurso pode relacionar-se a vários outros por tipos definidos. Ambas as
  pontas devem existir no registro comum.
- Uma versão pode ter vários eventos de revisão. Uma rejeição exige
  justificativa.
- Um reviewer não pode decidir uma submissão se estiver entre os contribuidores
  daquela versão, mesmo que possua vários papéis.

## Versionamento e publicação

- Alterações relevantes criam uma nova `ResourceVersion`; versões anteriores
  permanecem consultáveis.
- Estado editorial pertence à versão, para que um rascunho em revisão não
  substitua inadvertidamente a versão publicada.
- Uma aprovação válida de Reviewer com permissão explícita publica a nova
  versão; a versão publicada anterior permanece disponível até a transição
  concluída.
- A aplicação deverá disponibilizar publicamente somente a versão aprovada
  vigente.
- `ReviewEvent` preserva quem mudou o estado, quando e a justificativa.
- A estratégia física para apontar a versão publicada vigente, a concorrência
  de criação de versões e as transições permitidas ainda precisa ser aprovada.

## Integridade, constraints e índices candidatos

- PKs e FKs explícitas para recursos, versões, módulos, categorias e ambas as
  pontas de relações.
- Categoria única por recurso e pertencente ao módulo do recurso, garantida por
  FK composta com o módulo.
- Número de versão positivo e único dentro do recurso.
- Posição de passo positiva e única dentro da versão do caso de teste.
- Slug único no escopo a aprovar; módulo e idioma são candidatos para compor a
  constraint.
- Relações tipadas devem validar os módulos permitidos, impedir duplicidades
  conforme a regra aprovada e definir se autorrelações são válidas.
- Índices em FKs, chave de categoria por módulo, tags, estado editorial/data,
  origem/destino de relações, autoria e histórico de revisão.
- A pesquisa inicial usará PostgreSQL; índices específicos de busca dependem
  de consultas e medições, sem introduzir serviço externo antecipadamente.
- Exclusões não devem apagar em cascata histórico editorial, versões ou
  evidências; política de arquivamento e retenção continua pendente.

## Decisões necessárias antes do modelo definitivo

1. Tipos de identificador e escopo de unicidade de slug/idioma.
2. Vocabulário, hierarquia e administração de categorias, incluindo se uma
   troca de categoria exige histórico/versionamento; escopo e obrigatoriedade
   de tags.
3. Campos, formatos e validações específicos de TestCase Library, Error Atlas e
   SchemaVault.
4. Papéis, permissões, autoria, autorização e fluxos da identidade local.
5. Se relações apontam para o recurso lógico ou para uma versão específica;
   tipos válidos, direção, duplicidade e comportamento de arquivamento.
6. Representação da versão publicada vigente, transições editoriais,
   concorrência e regras de re-revisão.
7. Quando procedência/evidência é obrigatória, tratamento de licenças e
   processo para informação assistida por IA.
8. Regras de favoritos, feedback, auditoria, retenção e pesquisa no MVP.

## Limite

Este modelo é material de revisão. Não cria entidades C#, tabelas, endpoints,
contratos OpenAPI executáveis, dados de teste nem migrations. A implementação só
poderá começar após a auditoria, a revisão arquitetural e a aprovação explícita
do planejamento e do modelo definitivo.
