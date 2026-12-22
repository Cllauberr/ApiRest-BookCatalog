# TESTALUME | Pendências da Fase 0

**Status:** decisões principais aprovadas; pendências técnicas específicas permanecem

## Pendências bloqueantes

1. Manter .NET 10 LTS no MVP: revisão de 18/12/2026 confirmou .NET 10 e .NET
   11 ativos com o mesmo fim de suporte (14/11/2028); não há benefício
   suficiente para migrar ao STS agora. Atualizar runtimes para o patch .NET
   10.0.16 antes da validação compartilhada; reavaliar somente se hosting ou
   dependências exigirem.
2. PostgreSQL aprovado; desenvolvimento local nesta fase e staging a definir
   antes da validação compartilhada.
3. Identidade local com ASP.NET Core Identity/JWT e política híbrida
   RBAC+recurso aprovadas como base de planejamento; a fonte canônica será
   formada por tabelas próprias de autorização, sem `AspNetUserRoles` como
   segunda fonte. JWT mínimo sem snapshots de autorização; Backend consulta a
   fonte canônica por requisição e sem cache de grants no MVP. Definir o
   desenho de retirada/substituição dos endpoints de `User`/JWT legados e
   policies centralizadas. Módulo é o escopo padrão; EditorialAdmin
   pode estreitar grants de Contributor/Reviewer a recurso/fila no próprio
   módulo, com justificativa, e Contributor permanece limitado à própria
   autoria. Grants globais/entre módulos são de PlatformAdmin.
   Autoria principal e coautores explícitos, editáveis pelo Contributor
   responsável em rascunho e congelados na submissão, também foram
   selecionados; definir apenas sua apresentação no catálogo/histórico.
   `review.request-changes`, `review.approve`, `review.reject` e `appeal.decide`
   são permissões distintas; Reviewer recebe vínculos via `RolePermission`,
   EditorialAdmin somente grants individuais scoped de PlatformAdmin. Matriz e
   catálogo mínimo aprovados como base final de planejamento; mapeamento lógico
   de operações e verificações documentado. A versão 0.6 de
   `Contrato-REST-OpenAPI.md` registra rotas, shapes de DTO, paginação,
   concorrência e identidade como candidatos; revisar schemas, visibilidade de
   taxonomia, sessão/MFA e autorização por rota antes da implementação.
   Identity do produto começa limpa: não importar usuários/hashes nem aceitar
   JWT legado; `Member` após verificação de e-mail e contas administrativas
   provisionadas fora do signup. Grants de Contributor/Reviewer por EditorialAdmin
   dentro do próprio escopo, publicação após aprovação válida e MFA obrigatória
   para PlatformAdmin/EditorialAdmin antes do staging estão selecionados para
   planejamento. Direção de MFA selecionada: TOTP + códigos de recuperação de
   uso único, sem SMS, sujeita à compatibilidade com o provedor. Definir o
   fluxo emergencial de recuperação de MFA e parâmetros quantitativos de
   rate limiting/bloqueio. Contas comuns usam recuperação por e-mail verificado;
   recuperação administrativa exige segundo PlatformAdmin ou dupla
   verificação emergencial e auditoria.
4. A direção escolhida é manter CRA como referência e criar Next.js
   incrementalmente. Gate registrado: concluir auditoria, aprovar explicitamente
   o plano e o contrato/domínio da primeira fatia vertical, definir sessão para
   fluxos autenticados e critérios de aceite; substituir CRA somente após
   validar cada fatia. A recomendação de sessão em revisão é Next.js BFF com
   cookie `HttpOnly`/`Secure`/`SameSite`, token mantido no servidor e proteção
   CSRF; expiração, renovação, revogação, armazenamento compartilhado e
   topologia ainda precisam de decisão. Nenhuma migração está autorizada agora.
5. Next.js, React, Tailwind e Playwright aprovados como stack-alvo.
6. Política aprovada: preservar SQLite como arquivo e não importar dados
   automaticamente; contas/hashes não serão migrados. Inventário read-only
   concluído (integridade válida; 1 categoria, 2 produtos, 0 autores, 2
   usuários; nenhum valor consultado). Se conteúdo for reintroduzido, exigir
   reclassificação, mapping campo-a-campo, backup verificado, validação,
   rollback e aprovação explícita.
7. Estratégia de segredos aprovada: User Secrets local e secret store do
   provedor com injeção por ambiente em CI/hosting; nenhum segredo versionado
   ou fallback inseguro. Remover a chave JWT atualmente presente em
   `appsettings.json` antes de versionar/compartilhar e rotacioná-la se já
   tiver sido usada em contexto compartilhado.
8. A diretriz CORS foi aprovada: preservar o proxy do CRA local e, para chamadas
   diretas do browser à API, usar allowlist explícita por ambiente, sem
   wildcard; manter credenciais desligadas enquanto a autenticação usar Bearer.
   A recomendação de Next.js BFF evita chamadas diretas do browser no fluxo
   autenticado; se esse padrão não for adotado, revisar cookies/CSRF e manter
   a allowlist. Configurar origins somente após definir os ambientes de
   staging/produção.
9. O fluxo-base foi selecionado: submissões imutáveis, correção em nova versão,
   publicação após aprovação válida de Reviewer, preservando a versão anterior;
   arquivamento/retirada justificados e apelação por decisor diferente.
   Estados de versão (`Draft`, `InReview`, `ChangesRequested`, `Rejected`,
   `Published`) e disponibilidade (`Active`, `Archived`, `EmergencyBlocked`)
   são separados; publicação ocorre imediatamente após aprovação válida.
   Solicitar alterações exige comentário acionável; rejeição/retirada/bloqueio
   exigem justificativa e aprovação pode ser sem comentário. Não incluir
   segredos/dados pessoais desnecessários. Uma apelação por rejeição/retirada
   final, aberta por submitter/coautor e decidida por Reviewer/EditorialAdmin
   independente, sem conflito, sem reescrever a decisão original; definir
   prazo e SLA numérico antes do staging/implementação. Apelação aceita não
   publica: rejeição volta a `InReview` com outro Reviewer; arquivamento volta
   a `Active` se não houver bloqueio emergencial. Apelação negada preserva o
   estado original.
10. Diretriz de backup aprovada: sem automação na fase local; backup verificado
    antes de operações destrutivas/importações; exigir backups automáticos e
    teste de restauração antes da validação compartilhada. Definir frequência,
    retenção, RPO/RTO e responsáveis quando o hosting for escolhido; são
    bloqueadores para produção.
11. Provedor de staging não selecionado enquanto o desenvolvimento permanece
    local. Candidato em avaliação: Azure App Service Linux (API .NET e
    Frontend Next.js independentes), PostgreSQL Flexible Server e Key Vault;
    `Brazil South` somente se jurisdição/latência forem aprovadas. Antes da
    validação compartilhada, confirmar disponibilidade regional de cada
    serviço/SKU, dimensionamento, custo, operação e rollback. Requisitos
    mínimos: ambiente isolado e HTTPS, banco separado sem dados reais do
    SQLite, dados sintéticos, secret store próprio, CORS conforme topologia,
    MFA de PlatformAdmin/EditorialAdmin e backups automáticos com restauração
    testada.
12. Critérios funcionais de aceite alinhados às decisões aprovadas; metas
    quantitativas de latência, throughput, concorrência, disponibilidade e
    escala de busca serão definidas após o perfil de carga e o hosting, antes
    da aprovação para produção.
13. Auditoria append-only, sem segredos e com leitura restrita por papel/escopo
    foi aprovada como princípio. Classificação de dados proposta; adotar como
    padrão do MVP não exibir identidade de autores/coautores publicamente.
    Qualquer nome/pseudônimo público exige política de perfil e consentimento
    explícito. Identificar jurisdições e aprovar prazos, acesso de titulares e
    retenção antes da produção.
14. Arquivamento/retirada como remoção normal e regras de apelação
    (rejeição/retirada final, uma por decisão, submitter/coautor, decisor
    independente e sem conflito, sem publicação automática) foram selecionados.
    Definir prazo de apelação e processo de exclusão/anonimização exigido por
    privacidade/lei, incluindo o tratamento do histórico editorial e backups,
    antes da produção.

## Estado verificado do monorepo

- O Backend TESTALUME permanece em .NET 10 e usa PostgreSQL; SDK local 10.0.404
  e runtime 10.0.15 foram verificados. O target .NET 10 foi mantido após
  comparação com .NET 11; atualizar runtime para 10.0.16 antes da validação
  compartilhada.
- A migration inicial está aplicada somente ao banco local `testalume`; não
  houve importação do SQLite legado. A diretriz aprovada é preservar o arquivo
  e não importar automaticamente; conteúdo eventualmente útil exige
  reclassificação, mapping, backup e autorização explícita. Contas/hashes não
  serão migrados por essa estratégia.
- A suíte unitária tem 5 testes aprovados. O projeto de integração compila,
  mas não foi executado localmente por falta de Docker.
- O workflow de CI está configurado localmente para testar o Backend com
  PostgreSQL temporário; ainda não há execução remota validada.
- O Frontend continua React 17/CRA/JavaScript; sua estratégia de transição
  aprovada é mantê-lo como referência e criar Next.js incrementalmente; a
  migração ainda não está autorizada.
- O Backend chama `UseCors()`, mas não há política CORS configurada; a
  integração entre aplicações ainda não está validada. A política de
  planejamento aprovada preserva o proxy local e exige allowlist explícita para
  chamadas diretas; origins de staging/produção continuam pendentes.
- O código atual de Identity ainda é próprio (`User`, PBKDF2 e JWT), sem
  papéis; a direção aprovada para planejamento é Identity novo, sem migração
  dos usuários/hashes legados nem aceitação de JWT legado.
- A chave JWT está preenchida em `appsettings.json`; a política alvo está
  aprovada, mas a chave ainda precisa ser movida para User Secrets antes de
  versionamento/uso compartilhado. A inicialização já falha se `SecurityKey`
  estiver ausente.
- Papéis Public, Member, Contributor, Reviewer, EditorialAdmin e PlatformAdmin
  e a matriz de autorização foram aprovados como base final de planejamento;
  detalhar o catálogo completo de permissões e políticas por operação antes da
  implementação.
- A autenticação do Frontend legado usa uma rota incompatível com o Backend e
  guarda o token em `localStorage`; não há contrato de identidade aprovado.
- Swagger está disponível. O baseline do contrato do novo domínio está
  aprovado (`/api/v1`, paginação limitada por `page/pageSize` e
  `ProblemDetails` RFC 9457), mas endpoints, schemas e documento publicado em
  `contracts/` continuam pendentes.
- O worktree informa os arquivos do repositório como não rastreados; será
  necessário validar o fluxo de commit/push antes de depender do CI remoto.

## Questões sem evidência suficiente

- O campo `QuantityInPackage` possui uso real no domínio legado.
- O relacionamento Autor/Produto possui dados reais.
- Existem dados existentes além das seeds observadas.
- O sistema possui usuários reais além do inventário local.
- O banco atual possui dados adicionais não presentes no snapshot.
- Existe Frontend em produção fora do diretório fornecido.
- Existem pipelines fora do repositório atual.
- Existe infraestrutura externa não presente nos diretórios.
- Qual framework de Frontend é usado no projeto real além do React/CRA atual.

## Conclusão

A Fase 0 não está concluída para implementação.
Ela exige aprovação explícita das decisões fundamentais e confirmação dos dados reais antes de qualquer migração.
