# TESTALUME | Matriz de autorização e fluxo editorial

**Status:** matriz e catálogo mínimo aprovados como base final de planejamento; detalhes técnicos pendentes; sem implementação
**Referência:** ADR-009

Esta proposta traduz as regras aprovadas para planejamento em permissões,
escopos e relações de dados. Tipos físicos, políticas finais e migrations
continuam bloqueados até a conclusão da auditoria e aprovação do planejamento.

## Estados editoriais selecionados

Manter ciclos separados:

- Estado da versão: `Draft`, `InReview`, `ChangesRequested`, `Rejected` ou
  `Published`. Uma aprovação válida publica imediatamente a versão; não existe
  estado intermediário de aprovação à espera de publicação.
- Disponibilidade do recurso: `Active`, `Archived` ou `EmergencyBlocked`.
  Arquivar/bloquear afeta a leitura pública sem apagar versões ou eventos.
- Apelação é entidade/evento independente; não reescreve o estado nem os eventos
  da decisão original. Apelação aceita contra rejeição retorna a submissão para
  `InReview` com outro Reviewer; contra arquivamento, restaura `Active` se não
  existir bloqueio emergencial independente. Não publica automaticamente.
  Apelação negada mantém o estado original.
- Correções após `ChangesRequested` criam outra versão `Draft`; submissões e
  decisões anteriores permanecem no histórico. Somente versão `Published` de
  recurso `Active` aparece no catálogo público.

## Princípios de decisão

- Autorização híbrida: papel + permissão explícita + escopo + estado do recurso
  + conflito de interesse.
- Negação por padrão; toda requisição protegida é validada pelo Backend.
- Papéis não herdam privilégios pelo nome nem por uma hierarquia implícita.
- Um usuário pode ter mais de um papel. As permissões concedidas são limitadas
  pelo escopo, e regras de conflito sempre negam a ação incompatível.
- `Public` representa acesso anônimo, não necessariamente um papel armazenado
  em ASP.NET Core Identity.
- O Frontend pode ocultar ações indisponíveis, mas a API continua sendo a
  autoridade.

## Catálogo mínimo de permissões proposto

As chaves são nomes candidatos de ações, não autorização suficiente por si
sós. Cada uso protegido também valida escopo, estado do recurso, autoria,
conflito de interesse e atribuições vigentes.

| Chave candidata | Uso |
|---|---|
| `resource.read.draft` | Ler rascunhos/submissões visíveis ao usuário no seu escopo ou autoria |
| `resource.create` | Criar rascunho no escopo de Contributor |
| `resource.edit.own` | Editar rascunho próprio em estado editável |
| `resource.submit` | Submeter nova versão imutável |
| `review.queue.read` | Ler itens atribuídos ou visíveis na fila editorial |
| `review.queue.manage` | Atribuir Reviewer e administrar fila dentro do módulo delegado |
| `review.request-changes` | Solicitar correções com comentário acionável |
| `review.approve` | Aprovar e publicar nova versão |
| `review.reject` | Rejeitar submissão com justificativa |
| `appeal.decide` | Decidir apelação, sem conflito e sem ser o decisor original |
| `resource.security.inspect` | Inspecionar conteúdo restrito em incidente de segurança, com concessão justificada e auditada |
| `taxonomy.manage` | Gerenciar taxonomia no módulo delegado |
| `resource.archive` | Arquivar/retirar recurso com justificativa e auditoria |
| `resource.emergency-block` | Bloqueio emergencial por incidente, justificado e auditado |
| `authorization.scoped-role.assign` | Conceder Contributor/Reviewer em escopo permitido |
| `authorization.role.catalog.manage` | Gerenciar catálogo global de papéis |
| `authorization.permission.catalog.manage` | Gerenciar catálogo e vínculo papel-permissão |
| `authorization.permission.assign` | Conceder permissão individual scoped |
| `identity.account.manage` | Administrar contas e ativação |
| `configuration.manage` | Administrar configuração técnica/global |
| `audit.editorial.read` | Consultar histórico editorial no escopo permitido |
| `audit.security.read` | Consultar auditoria técnica/administrativa |
| `favorite.manage` / `collection.manage` | Administrar favoritos/coleções próprios |
| `feedback.create` / `suggestion.create` | Criar feedback/sugestão em nome próprio |

Direção de associação para planejamento:

- `Public`: leitura publicada é política anônima; não exige papel armazenado.
- `Member`: operações pessoais de favorito/coleção, feedback e sugestão.
- `Contributor`: criar, editar próprio e submeter; autoria/escopo continuam
  validados por recurso.
- `Reviewer`: leitura da fila e permissões explícitas `review.*` e
  `appeal.decide` por vínculos `RolePermission`; decisão de apelação sempre
  distinta do decisor original e sem conflito.
- `EditorialAdmin`: gerenciar fila, taxonomia, arquivar e atribuir
  Contributor/Reviewer em seu módulo. Não recebe permissões `review.*` ou
  `appeal.decide` pelo papel; decisão editorial/apelação depende de grant
  individual scoped de PlatformAdmin.
- `PlatformAdmin`: administração de contas, catálogos globais,
  concessões globais/individuais, configuração e auditoria técnica; bloqueio
  emergencial não concede decisão editorial nem leitura de rascunhos.

O catálogo mínimo e as associações acima foram aprovados como base de
planejamento, não como schema. A vinculação definitiva a endpoints, estados e
regras de auditoria será detalhada no contrato técnico.

## Mapeamento lógico de operações e autorização

O mapeamento lógico abaixo foi relacionado às rotas candidatas no
[contrato REST](../../Contrato-REST-OpenAPI.md). Paths, payloads e schemas
finais ainda dependem de revisão; cada operação implementada deve aplicar
estas verificações no Backend.

| Operação lógica | Permissão/política | Verificações obrigatórias |
|---|---|---|
| Pesquisar/ler catálogo público | Política anônima `resource.read.published` | Retornar somente a versão `Published` vigente de recurso `Active`; arquivado/bloqueado e conteúdo não publicado não entram na busca |
| Ler rascunho/submissão | `resource.read.draft` | Contributor: autoria própria; Reviewer: atribuição/fila; EditorialAdmin: módulo delegado; PlatformAdmin apenas com `resource.security.inspect` concedida a outro administrador, com incidente, prazo e auditoria |
| Criar rascunho | `resource.create` | Grant Contributor ativo no módulo; gravar autor principal; novo estado `Draft` |
| Editar rascunho | `resource.edit.own` | Autor/coautor designado com grant Contributor; estado ainda `Draft`; registrar contribuidores e alterações |
| Submeter versão | `resource.submit` | Grant Contributor no módulo; versão `Draft`; congelar conteúdo e autoria/coautoria; registrar submissão imutável |
| Ler fila | `review.queue.read` | Reviewer apenas itens atribuídos/no escopo; EditorialAdmin apenas fila do módulo delegado |
| Atribuir Reviewer/gerir fila | `review.queue.manage` | EditorialAdmin no próprio módulo; grant de Reviewer não cruza módulo; registrar concessor e justificativa |
| Solicitar alterações | `review.request-changes` | Reviewer atribuído ou grant individual para EditorialAdmin; estado `InReview`; sem conflito; comentário acionável |
| Aprovar/publicar | `review.approve` | Reviewer atribuído ou grant individual scoped para EditorialAdmin; estado `InReview`; sem conflito; publicar atomicamente e preservar histórico |
| Rejeitar | `review.reject` | Mesmas verificações de atribuição/escopo e conflito; justificativa obrigatória; permitir apelação elegível |
| Decidir apelação | `appeal.decide` | Uma apelação elegível; ator diferente do decisor original e sem conflito; decisão append-only; não publicar automaticamente |
| Gerir taxonomia | `taxonomy.manage` | EditorialAdmin dentro do módulo delegado; alterações não afetam outros módulos |
| Arquivar/restaurar | `resource.archive` | EditorialAdmin no módulo; motivo obrigatório; evento auditável; preservação de versões |
| Bloqueio emergencial | `resource.emergency-block` | PlatformAdmin; incidente e justificativa obrigatórios; auditoria; não equivale a decisão editorial |
| Conceder papéis scoped | `authorization.scoped-role.assign` | EditorialAdmin só Contributor/Reviewer dentro do próprio módulo; PlatformAdmin para grants globais/entre módulos; impedir autoelevação |
| Conceder permissão individual | `authorization.permission.assign` | Somente PlatformAdmin; escopo validado; impedir grant a si próprio; auditar |
| Administrar catálogo de papéis/permissões, contas e configuração | `authorization.role.catalog.manage`, `authorization.permission.catalog.manage`, `identity.account.manage`, `configuration.manage` | PlatformAdmin; MFA; trilha administrativa; nunca conceder autoridade editorial implicitamente |
| Consultar auditoria | `audit.editorial.read` ou `audit.security.read` | Limitar registros ao papel/escopo e finalidade; não expor segredos; auditar acesso administrativo quando aplicável |
| Favoritos/coleções/feedback/sugestões próprios | `favorite.manage`, `collection.manage`, `feedback.create`, `suggestion.create` | Identidade ativa; limitar o alvo aos dados do próprio usuário e validar status/visibilidade do recurso |

Para recurso inexistente ou cuja existência deva ser ocultada, responder 404.
Para recurso conhecido cuja operação não é autorizada, responder 403. A
ausência de autenticação resulta em 401. Essa distinção deve ser compatível com
o baseline RFC 9457 e não pode revelar conteúdo protegido.

## Matriz de papéis e permissões

| Ação | Public | Member | Contributor | Reviewer | EditorialAdmin | PlatformAdmin |
|---|---|---|---|---|---|---|
| Ler recursos publicados | Sim | Sim | Sim | Sim | Sim | Sim |
| Ler rascunhos/submissões | Não | Não | Próprios e autorizados | Fila atribuída | Escopo editorial | Não por padrão; exceção de segurança explicitamente autorizada e auditada |
| Favoritos, coleções, feedback e sugestões | Não | Próprios | Se também tiver Member | Se também tiver Member | Se também tiver Member | Se também tiver Member |
| Criar rascunho | Não | Não; pode sugerir | Sim, no escopo | Não por ser Reviewer | Não por ser EditorialAdmin | Não por ser PlatformAdmin |
| Editar rascunho próprio | Não | Não | Sim | Não; solicita correção | Não; solicita correção | Não |
| Propor nova versão de conteúdo publicado | Não | Sugestão | Sim, no escopo | Não em nome do autor | Não diretamente | Não |
| Submeter para revisão | Não | Sugestão | Sim | Não em nome próprio | Não em nome próprio | Não |
| Revisar submissão atribuída | Não | Não | Não | Sim, no escopo e sem conflito | Gestão da fila; sem revisar pelo papel | Não por ser PlatformAdmin |
| Solicitar alterações | Não | Não | Não | `review.request-changes` via RolePermission, no escopo e sem conflito | Somente com grant individual scoped de PlatformAdmin e sem conflito | Não por ser PlatformAdmin |
| Aprovar/publicar | Não | Não | Não | `review.approve` via RolePermission, no escopo e sem conflito | Somente com grant individual scoped de PlatformAdmin e sem conflito | Não por ser PlatformAdmin |
| Rejeitar | Não | Não | Não | `review.reject` via RolePermission, justificativa obrigatória, no escopo e sem conflito | Somente com grant individual scoped de PlatformAdmin, justificativa e sem conflito | Não por ser PlatformAdmin |
| Decidir apelação | Não | Não | Não | `appeal.decide` via RolePermission, sem ser decisor original e sem conflito | Somente grant individual scoped de PlatformAdmin, sem conflito | Não por ser PlatformAdmin |
| Gerenciar taxonomia e atribuir revisores | Não | Não | Não | Não | Sim, no escopo editorial | Não |
| Arquivar/retirar de circulação | Não | Não | Não | Não, salvo permissão explícita separada | Sim, com justificativa e auditoria | Bloqueio emergencial apenas, justificado e auditado |
| Administrar usuários, papéis e permissões globais | Não | Não | Não | Não | Não | Sim |
| Administrar configuração técnica/global | Não | Não | Não | Não | Não | Sim |
| Consultar histórico e auditoria | Não | Próprias contribuições | Próprias contribuições | Versões/revisões no escopo | Histórico editorial do escopo | Auditoria técnica/administrativa |
| Aprovar a própria contribuição | Não | Não | Não | Não | Não | Não |

`Member` não concede permissão para criar ou publicar conteúdo editorial.
Acumular papéis não remove a verificação de autoria/conflito. O papel
`EditorialAdmin` não concede permissões de decisão de revisão automaticamente.

Diretrizes selecionadas para planejamento:

- Atribuir `Member` após verificação de e-mail/ativação; isso não concede
  permissões editoriais.
- Uma aprovação válida de Reviewer com permissão explícita publica a nova
  versão. A versão publicada atual continua disponível até a transição ser
  concluída; não há etapa redundante de publicação por EditorialAdmin.

## Matriz de escopo por módulo

| Papel | TestCase Library | Error Atlas | SchemaVault | Módulos das Fases 2 e 3 |
|---|---|---|---|---|
| Public | Leitura publicada | Leitura publicada | Leitura publicada | Leitura publicada |
| Member | Funções pessoais; sem rascunhos globais | Funções pessoais; sem rascunhos globais | Funções pessoais; sem rascunhos globais | Funções pessoais; sem rascunhos globais |
| Contributor | Concessão explícita; conteúdo próprio | Concessão explícita; conteúdo próprio | Concessão explícita; conteúdo próprio | Sem grant automático; atribuição explícita |
| Reviewer | Módulo/fila/recurso atribuídos | Módulo/fila/recurso atribuídos | Módulo/fila/recurso atribuídos | Sem grant automático; atribuição explícita |
| EditorialAdmin | Administração editorial do módulo atribuído | Administração editorial do módulo atribuído | Administração editorial do módulo atribuído | Sem grant automático; atribuição explícita |
| PlatformAdmin | Escopo técnico global; sem autoridade editorial automática | Escopo técnico global; sem autoridade editorial automática | Escopo técnico global; sem autoridade editorial automática | Escopo técnico global; sem autoridade editorial automática |

A introdução de um módulo novo não concede permissões automaticamente.
Restrições de recurso e autoria continuam aplicáveis dentro de qualquer escopo.
Grants editoriais usam módulo como escopo padrão. EditorialAdmin pode limitar
grants de Contributor/Reviewer a recurso ou fila dentro dos próprios módulos,
com justificativa registrada; um grant de recurso deve pertencer ao módulo
delegado. Contributor continua limitado à própria autoria. Grants globais ou
que cruzem módulos são concedidos apenas por PlatformAdmin.

PlatformAdmin define papéis, permissões e concessões globais, e concede
permissões individuais scoped. EditorialAdmin pode atribuir escopo de
Contributor e Reviewer somente nos módulos sob sua responsabilidade; isso não
permite criar papéis, alterar o catálogo de permissões nem conceder
PlatformAdmin. Reviewer recebe permissões de decisão por vínculos explícitos
RolePermission; cada permissão concedida a EditorialAdmin exige grant individual
scoped de PlatformAdmin, não é herdada do papel.

## Modelo lógico de identidade, permissões e autoria

| Entidade lógica | Relação/uso proposto |
|---|---|
| `IdentityUser` | Nova conta local do produto, gerenciada por ASP.NET Core Identity; não é importada do catálogo legado; referenciada por IDs em autoria, submissões, revisões e auditoria |
| `AuthorizationRole` | Catálogo próprio de papéis `Member`, `Contributor`, `Reviewer`, `EditorialAdmin` e `PlatformAdmin`; sem semântica hierárquica implícita |
| `Permission` | Catálogo de chaves explícitas, por exemplo `review.request-changes`, `review.approve`, `review.reject`, `appeal.decide`, `taxonomy.manage` e `identity.role.manage` |
| `RolePermission` | Relação N:N entre papel e permissão explícita |
| `ScopedRoleAssignment` | Concede papel a usuário no escopo global, de módulo ou de recurso, com responsável pela concessão, datas, revogação e justificativa |
| `ScopedPermissionAssignment` | Concede uma permissão diretamente a um usuário em escopo de módulo/recurso, com concessor, datas, revogação e justificativa; usado para grants excepcionais a `EditorialAdmin` e inspeção de segurança |
| `ResourceVersionContributor` | Relação N:N entre versão e usuários que contribuíram; identifica autor principal e coautores, registra todos os responsáveis por alterações relevantes e bloqueia revisão em conflito |
| `ContributionSubmission` | Liga uma versão imutável ao submitter, data, estado da submissão e histórico de reenvio; congela a lista de autoria/coautoria no envio |
| `ReviewEvent` | Registra reviewer, decisão, comentários, justificativa, estado anterior/novo e submissão/versionamento associado; append-only |
| `EditorialAppeal` | Registra decisão final contestada, solicitante, justificativa, designação e resultado; uma apelação por decisão, aberta pelo submitter ou coautor e avaliada por Reviewer/EditorialAdmin diferente do decisor original |
| `AdministrativeAuditEvent` | Registra concessões/revogações, alterações técnicas, arquivamento e bloqueio emergencial, com ator, alvo, motivo e data; append-only |

Cardinalidades candidatas:

- Usuário N:N papéis/permissões efetivas por atribuições explícitas e
  `RolePermission` e `ScopedPermissionAssignment`.
- Papel N:N permissões.
- Atribuição de papel pertence a um usuário e a um papel; seu escopo pode ser
  global, módulo ou recurso, conforme validação da combinação.
- Grant individual de permissão pertence a um usuário e a uma permissão; é
  limitado a módulo/recurso e não altera as permissões do papel.
- Versão N:N contribuidores.
- Versão 1:N submissões/eventos de revisão; cada evento tem um ator identificado.
- Decisão editorial 0:N apelações; cada apelação tem solicitante e decisor
  distintos do decisor original.
- Usuário 1:N eventos administrativos como ator e como alvo, quando aplicável.

ASP.NET Core Identity gerencia contas e autenticação. As entidades próprias
`AuthorizationRole`, `Permission`, `RolePermission`, `ScopedRoleAssignment` e
`ScopedPermissionAssignment` são a fonte canônica de autorização; não usar
`AspNetUserRoles` como uma segunda fonte de atribuições. `Reviewer` recebe
vínculos explícitos para `review.request-changes`, `review.approve` e
`review.reject`, limitados por escopo e conflito. Um `EditorialAdmin` só recebe
cada permissão necessária por grant individual scoped de PlatformAdmin. O JWT
contém identidade e não incorpora uma cópia de
permissões/escopos. O token mínimo identifica o usuário e contém os metadados
de autenticação necessários; o Backend consulta a fonte canônica em cada
operação protegida e centraliza policies e checagens de recurso. Não haverá
cache de grants no MVP até haver perfil de carga e estratégia de invalidação.
Retornar 404 para recursos inexistentes ou cuja existência deva ser ocultada;
usar 403 quando o recurso for conhecido, mas a operação não for autorizada.

## Regras de autoria e conflito de interesse

- O Backend compara reviewer com todos os colaboradores da versão submetida,
  não apenas com o submitter.
- Cada versão identifica um autor principal e pode ter coautores explícitos.
  O Contributor responsável pode registrar/atualizar a lista enquanto a versão
  for rascunho; a submissão congela a autoria daquela versão.
- Se houver conflito, negar aprovação/rejeição por aquele reviewer e permitir
  atribuição de outra pessoa autorizada.
- A decisão permanece negada mesmo que o usuário acumule outro papel.
- Solicitar alterações cria comentários/instruções; o reviewer não altera o
  conteúdo original.
- Solicitação de alterações exige ao menos um comentário acionável ligado à
  versão analisada; rejeição, arquivamento/retirada e bloqueio emergencial
  exigem justificativa. Comentário de aprovação é opcional.
- Comentários e justificativas não podem conter segredos nem dados pessoais
  desnecessários.
- Uma versão submetida não é sobrescrita. A correção gera rascunho/versão
  posterior e nova submissão.
- Alterações de autoria após submissão exigem nova versão; nenhum colaborador
  registrado pode revisar/aprovar a submissão correspondente.
- A versão publicada atual continua visível até a nova versão ser aprovada.
- Contributors/Reviewers não excluem versões publicadas.
- Contributors não excluem conteúdos de outros usuários nem alteram categorias
  globais ou permissões.
- `EditorialAdmin` pode retirar ou arquivar conteúdo com justificativa e
  auditoria, mas não editar diretamente conteúdo publicado.
- Arquivamento/retirada é a forma normal de remoção editorial; exclusão física
  somente por obrigação legal/privacidade, conforme processo aprovado.
- Uma apelação é designada a pessoa diferente do decisor original; a decisão
  da apelação e seus motivos entram no histórico append-only. Abertura é
  permitida ao submitter ou coautor registrado, uma vez por rejeição/retirada
  final; solicitação de alterações segue o fluxo de nova versão. O decisor deve
  ser Reviewer ou EditorialAdmin autorizado, sem conflito de autoria; PlatformAdmin
  não atua como árbitro editorial. Se aceita contra rejeição, a decisão é
  anulada e a submissão volta a `InReview` para outro Reviewer independente;
  não há publicação automática. Se aceita contra arquivamento, o recurso volta
  a `Active` somente se não houver bloqueio emergencial independente. Apelação
  negada preserva o estado original.
- `PlatformAdmin` pode bloquear conteúdo em incidente de segurança/privacidade,
  com justificativa obrigatória e trilha de auditoria; isso não equivale a
  aprovação editorial.
- Somente `PlatformAdmin` administra papéis/permissões globais. Impedir
  autoelevação, concessão de `PlatformAdmin` por `EditorialAdmin` e remoção do
  último administrador ativo.
- Novas contas são criadas pelo fluxo de identidade do produto; não migrar
  usuários/hashes legados nem aceitar JWT do catálogo legado. Concessões
  administrativas são provisionadas fora do fluxo público e auditadas.
- Nenhum ator pode conceder a si próprio papel, permissão ou escopo ampliado;
  grants devem ter concedente identificado e evento de auditoria.
- MFA obrigatória para `PlatformAdmin` e `EditorialAdmin` antes do staging.
  Direção selecionada: TOTP e códigos de recuperação de uso único, sem SMS;
  validar compatibilidade no provedor de identidade. Recuperação administrativa
  deve ser auditada e não pode desproteger a última conta PlatformAdmin ativa.
- Recuperação de conta comum por endereço verificado, token de uso único e
  resposta que não confirme a existência da conta. Reset de MFA administrativa
  requer aprovação de outro PlatformAdmin ativo ou procedimento emergencial
  documentado, com dupla verificação e auditoria.
- Aplicar rate limiting e bloqueio temporário em tentativas suspeitas, sem
  alteração automática de papéis. Parâmetros quantitativos ficam para o desenho
  técnico e o perfil de risco/hosting.

## Fluxo UML proposto

```mermaid
sequenceDiagram
    actor C as Contributor
    participant API as Backend
    participant EA as EditorialAdmin
    participant R as Reviewer
    participant P as Catálogo público

    C->>API: Criar/editar rascunho próprio
    API->>API: Validar papel, módulo, autoria e estado
    C->>API: Submeter nova versão
    API->>API: Congelar versão e registrar submissão
    API-->>EA: Item aguardando atribuição/revisão
    EA->>API: Atribuir reviewer no escopo
    R->>API: Abrir submissão atribuída
    API->>API: Validar escopo e conflito de interesse
    alt Há conflito de autoria
        API-->>R: Negar decisão e exigir outro reviewer
    else Sem conflito
        R->>API: Revisar e registrar decisão
        alt Solicitar alterações
            API->>API: Preservar versão submetida e registrar evento
            API-->>C: Solicitar correções para nova versão
        else Rejeitar
            R->>API: Registrar justificativa
            API->>API: Manter conteúdo fora do catálogo público
        else Aprovar
            API->>API: Publicar nova versão em transação e preservar anterior
            API-->>P: Disponibilizar versão publicada vigente
        end
    end
    EA->>API: Arquivar/retirar conteúdo, se autorizado
    API->>API: Exigir justificativa e registrar auditoria
    Note over P: Apenas versões aprovadas/publicadas são exibidas
```

## Decisões ainda pendentes para aprovação

1. Detalhar a vinculação das chaves aprovadas a endpoints, verificações de
   recurso e eventos de auditoria antes da implementação. A matriz de papéis,
   catálogo mínimo e limites de escopo estão aprovados como base final de
   planejamento.
2. Critérios operacionais para escolher narrowing de grants a recurso/fila
   em vez do módulo inteiro. Autoridade e justificativa para narrowing foram
   selecionadas para planejamento.
3. Como exibir autoria principal e coautores no catálogo e no histórico.
4. Formato estruturado e validação de comentários/justificativas; requisitos
   mínimos por decisão estão selecionados. Definir SLA numérico e metas de
   fila antes do staging; monitorar a fila até lá.
5. Prazo de retenção da auditoria, histórico de papéis e dados de revisão;
   eventos append-only e acesso por papel/escopo são princípios aprovados.
6. Prazo de apelação e processo de exclusão física exigida por privacidade/lei
   e exclusão/anonimização de contas. Escopo, elegibilidade e limite de uma
   apelação por decisão final estão selecionados; arquivamento é a remoção
   normal e a decisão é independente.
7. Validar TOTP/códigos de recuperação com o provedor escolhido; definir o
   procedimento emergencial e os parâmetros de rate limiting/bloqueio no
   desenho técnico.
8. Desenho de policies centralizadas, consultas eficientes e validação de
   escopo em cada operação protegida; claims mínimos, consulta canônica por
   requisição e sem cache de grants no MVP estão selecionados.

Matriz e modelo lógico estão aprovados como base de planejamento. Eventos de
auditoria serão append-only, com acesso restrito e sem segredos; o prazo será
definido antes da produção, após requisitos legais e de hosting. A aprovação
não autoriza implementação.

## Limite

Este documento e o ADR-009 autorizam somente refinamento documental. Não criar
classes, endpoints, políticas em runtime, migrations, seeds ou alterações na
autenticação atual antes da aprovação explícita do planejamento final.
