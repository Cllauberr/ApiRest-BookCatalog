# ADR-009: Autorização híbrida por papel, recurso e escopo

**Status:** matriz e modelo lógico aprovados como base final de planejamento; detalhes técnicos e implementação pendentes
**Data:** 17 de dezembro de 2026

## Contexto

O MVP prevê conteúdo público, contribuições de usuários, revisão humana,
moderação e administração técnica. Um RBAC global simples não representa o
escopo por módulo/recurso nem os conflitos de autoria. Usar apenas ACLs por
recurso aumentaria a complexidade operacional e dificultaria a revisão das
permissões.

## Decisão para planejamento

Detalhar um modelo híbrido RBAC + autorização baseada em recurso e escopo:

- ASP.NET Core Identity é a direção selecionada para contas locais e
  autenticação do MVP, com JWT para a API.
- A identidade do novo produto começa sem importar usuários/hashes legados e
  sem aceitar os JWTs do catálogo legado. Contas novas recebem `Member` após
  verificação de e-mail; contas administrativas são provisionadas fora do
  fluxo público, com auditoria e MFA.
- ASP.NET Core Identity gerencia contas/autenticação; tabelas próprias do
  domínio são a fonte canônica de papéis, permissões e concessões com escopo.
  O JWT identifica o usuário e não contém snapshots de permissões/escopos;
  o Backend consulta a fonte canônica em cada operação protegida, sem cache de
  grants no MVP até existir perfil de carga e estratégia de invalidação.
- Permissões são explícitas; nomes de papéis não implicam hierarquia.
- Um usuário pode acumular papéis, mas conflito de interesse e escopo sempre
  restringem as permissões efetivas.
- Atribuir `Member` após verificação de e-mail; isso não confere privilégios
  editoriais.
- Usar módulo como escopo editorial padrão; Reviewers podem ser limitados a
  recurso/fila quando necessário.
- EditorialAdmin pode atribuir escopo de Contributor e Reviewer apenas nos
  módulos sob sua responsabilidade e estreitar esses grants a recurso/fila
  dentro do módulo, com justificativa auditável. Contributor continua limitado
  à própria autoria. Grants globais ou entre módulos permanecem com
  PlatformAdmin.
- `review.request-changes`, `review.approve` e `review.reject` são permissões
  distintas. Reviewer as recebe por vínculos explícitos papel-permissão,
  sempre limitados por escopo e conflito; EditorialAdmin só recebe cada uma
  por grant individual scoped de PlatformAdmin. `appeal.decide` é distinta e
  também exige vínculo explícito para Reviewer ou grant individual scoped de
  PlatformAdmin para EditorialAdmin.
- Contribuições, revisões e ações administrativas são verificadas no Backend,
  por padrão negadas e auditadas.
- Usar 404 para recurso inexistente ou cuja existência deva ser ocultada; 403
  para recurso conhecido cuja operação não é autorizada.
- PlatformAdmin não lê rascunhos por padrão; inspeção em incidente exige
  `resource.security.inspect` concedida a outro administrador, com motivo,
  prazo e auditoria.
- Uma aprovação válida de Reviewer com `review.approve` publica a nova versão;
  a versão publicada anterior permanece disponível até a transição concluída.
- MFA será obrigatória para `PlatformAdmin` e `EditorialAdmin` antes do
  staging; a direção é TOTP com códigos de recuperação de uso único, sem SMS,
  sujeita à compatibilidade com o provedor.
- Direção de planejamento para MFA: TOTP e códigos de recuperação de uso único;
  SMS não será fator. Recuperação administrativa deve ser auditada e não pode
  remover a proteção da última conta PlatformAdmin ativa.
- Recuperação de conta comum usará endereço verificado, token de uso único e
  resposta que não revele a existência da conta. Reset de MFA administrativa
  requer outro PlatformAdmin ativo ou procedimento emergencial com dupla
  verificação e auditoria.
- Aplicar rate limiting e bloqueio temporário em tentativas suspeitas; não
  alterar papéis automaticamente. Limites numéricos serão definidos no desenho
  técnico.
- O Frontend apenas apresenta ações autorizadas; nunca é mecanismo de segurança.
- A política detalhada e seu modelo lógico estão na
  [proposta de autorização](docs/security/authorization-model-proposal.md).

## Papéis definidos para o planejamento

- **Public:** acesso anônimo somente a conteúdo publicado.
- **Member:** recursos pessoais, favoritos, coleções, feedback e sugestões.
- **Contributor:** cria/edita rascunhos próprios e submete conteúdo ou proposta
  de atualização dentro do escopo autorizado.
- **Reviewer:** analisa, solicita alterações, aprova ou rejeita conteúdo nos
  módulos/recursos atribuídos, exceto quando houver conflito de autoria.
- **EditorialAdmin:** administra taxonomias e o fluxo editorial dentro do
  escopo designado; não administra usuários ou permissões técnicas.
- **PlatformAdmin:** administra contas, papéis, permissões e configurações
  técnicas; não recebe autoridade editorial automaticamente.

O conjunto de papéis foi definido para planejamento. As permissões de decisão
de revisão são distintas; Reviewer as recebe por vínculos explícitos de papel,
enquanto EditorialAdmin só pode recebê-las por grants individuais scoped de
PlatformAdmin.

## Regras obrigatórias

- Negar por padrão e autorizar cada operação protegida no Backend.
- Aplicar escopo de módulo/recurso a Contributors, Reviewers e EditorialAdmins.
- Impedir que autor, submitter ou colaborador da versão aprove sua própria
  contribuição.
- Registrar autor principal e coautores por versão; a lista é editável pelo
  Contributor responsável enquanto rascunho e congela na submissão. Todos os
  colaboradores registrados são considerados no conflito de interesse.
- Tratar versões publicadas como imutáveis; alterações criam nova versão.
- Manter a versão publicada disponível até a aprovação da nova versão.
- Separar o estado editorial da versão da disponibilidade do recurso. A
  aprovação publica imediatamente; correções iniciam nova versão `Draft`.
  Arquivamento ou bloqueio muda a disponibilidade sem apagar histórico.
- Registrar apelações separadamente, sem reescrever a decisão original.
  Apelação aceita contra rejeição retorna a submissão para `InReview` com
  Reviewer independente; contra arquivamento, restaura `Active` se não houver
  bloqueio emergencial independente. Nunca publica automaticamente; apelação
  negada mantém o estado original.
- Usar arquivamento/retirada de circulação como remoção editorial normal;
  exclusão física somente por obrigação legal/privacidade e após processo
  aprovado.
- Permitir uma apelação por decisão final de rejeição/retirada, aberta pelo
  submitter ou coautor registrado. Solicitação de alterações segue pela nova
  versão. Um Reviewer com `appeal.decide` ou EditorialAdmin com grant
  individual scoped dessa permissão, diferente do decisor original e sem
  conflito, decide; PlatformAdmin não atua como árbitro
  editorial. Apelação aceita contra rejeição reabre a submissão para outro
  Reviewer; contra arquivamento, restaura `Active` se não houver bloqueio
  emergencial independente. Nunca publica automaticamente; apelação negada
  mantém o estado original. O prazo será definido antes do staging.
- Preservar comentários, versões, decisões e trilha de auditoria.
- Manter eventos de revisão e administração append-only, com leitura restrita
  por papel/escopo; nunca registrar senha, token ou segredo. Definir prazos de
  retenção antes da produção, após confirmar requisitos legais e de hosting.
- Impedir elevação de privilégios pelo próprio usuário e concessão de
  `PlatformAdmin` por `EditorialAdmin`; nenhum ator pode conceder a si próprio
  papel, permissão ou ampliação de escopo.
- Proteger a última conta PlatformAdmin ativa.
- Exigir justificativa para rejeição, retirada editorial e bloqueio emergencial.
- Solicitação de alterações exige comentário acionável ligado à versão;
  comentário de aprovação é opcional. Comentários não devem conter segredos
  ou dados pessoais desnecessários. SLA numérico da fila será definido antes
  do staging.
- Rejeição exige `review.reject` e justificativa; aprovação exige
  `review.approve` e publica a versão imediatamente.

## Alternativas avaliadas

1. **RBAC global simples:** fácil de entender inicialmente, mas não cobre
   restrições por módulo, recurso, autoria e conflito de interesse. Rejeitada
   como modelo completo.
2. **ACL por usuário e recurso para toda ação:** flexível, mas gera muitas
   concessões individuais e maior custo de administração. Rejeitada como
   mecanismo único.
3. **RBAC com escopo e verificações de recurso:** combina papéis explícitos,
   permissões, escopo e regras de autoria. Selecionada para detalhamento.

## Consequências

- A implementação exigirá matriz de permissões, modelo de escopo e testes de
  autorização antes de expor fluxos editoriais.
- Grants não serão duplicados entre `AspNetUserRoles` e tabelas de escopo;
  policies e eventual cache devem respeitar as revogações no repositório
  canônico.
- Grants individuais de permissão devem ser auditados e não alteram a
  permissão associada ao papel.
- Papéis não poderão ser tratados como níveis hierárquicos.
- A separação entre administração editorial e técnica deverá aparecer tanto
  nas permissões quanto na auditoria.
- Não são autorizadas classes, endpoints, migrations ou alterações no login
  atual por este ADR.

## Pendências para aprovação final

A matriz e o modelo lógico foram aprovados como base final de planejamento.
A fonte canônica, catálogo mínimo de permissões e autoridade para narrowing de
escopo também foram selecionados. O mapeamento lógico e as rotas candidatas
estão registrados na proposta de autorização e no contrato REST; revisar a
matriz contra os paths/schemas finais, detalhar vínculos técnicos com
identidade/contribuições/revisões e fechar políticas de privacidade/retenção
e critérios de teste antes da implementação. Até lá, a política é uma
especificação de planejamento, não uma autorização de implementação.
