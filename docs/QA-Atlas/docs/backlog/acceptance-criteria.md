# TESTALUME | Critérios de aceite iniciais

**Status:** base funcional aprovada para planejamento; metas não funcionais quantitativas pendentes

## Critérios gerais

- Nenhum recurso externo pode ser publicado sem procedência registrada.
- Nenhum dado pessoal real pode ser usado em testes.
- Nenhum segredo pode ser armazenado em código ou contrato público.
- A leitura pública retorna apenas a versão publicada vigente; rascunhos e
  submissões não são públicos.
- Todo recurso publicado deve ter estado, módulo, categoria, versão e
  procedência aplicável.
- O estado editorial da versão é separado da disponibilidade do recurso:
  somente versão `Published` de recurso `Active` é pública; `Archived` e
  `EmergencyBlocked` não apagam versões ou auditoria.
- Uma versão publicada é imutável. Alterações geram nova versão; a versão
  atual permanece disponível até a nova ser aprovada e publicada.
- Aprovação válida publica imediatamente; solicitação de alterações gera nova
  versão `Draft` e preserva submissões/decisões anteriores.
- A remoção editorial normal arquiva/retira o recurso da leitura pública sem
  apagar versões ou auditoria. Exclusão física só ocorre por processo
  autorizado de privacidade/obrigação legal.
- Uma rejeição/retirada final pode receber uma apelação pelo submitter ou
  coautor registrado; no máximo uma por decisão. Ela exige `appeal.decide` e é
  decidida por pessoa diferente do decisor original e sem conflito, ficando
  registrada. Se aceita, reabre a revisão para outro Reviewer ou restaura o
  recurso arquivado sem bloqueio emergencial; nunca publica automaticamente.
  Se negada, mantém o estado original.
- Solicitar alterações exige comentário acionável ligado à versão; rejeição,
  arquivamento/retirada e bloqueio emergencial exigem justificativa. Comentário
  de aprovação é opcional.
- Comentários/justificativas não incluem segredos nem dados pessoais
  desnecessários.
- Frontend não pode garantir regras que não existem no Backend.
- Operações protegidas são negadas por padrão e autorizadas no Backend com
  papel, permissão explícita, escopo, estado do recurso e conflito de interesse.
- Autores, submitters e demais contribuidores da versão não podem aprovar ou
  rejeitar a própria submissão.
- Cada versão registra um autor principal e coautores explícitos; Contributor
  responsável pode ajustar a lista em rascunho e a submissão a congela.
- No MVP, respostas públicas não expõem e-mail, IDs ou nomes de contribuidores;
  atribuição pública só pode ser habilitada depois de política de perfil e
  consentimento explícito.
- `Member` é atribuído após verificação de e-mail/ativação e não concede
  privilégios editoriais.
  EditorialAdmin pode conceder Contributor/Reviewer apenas nos módulos sob sua
  responsabilidade; somente PlatformAdmin administra permissões globais.
- Uma aprovação válida de Reviewer com permissão explícita publica a nova
  versão sem uma etapa redundante de publicação.
- Aprovar, rejeitar e solicitar alterações exigem permissões distintas;
  rejeição exige justificativa e solicitação de alterações exige comentário
  acionável.
- Cada operação protegida verifica grant vigente, escopo, estado e conflito no
  Backend; recurso oculto/inexistente não revela conteúdo e responde conforme
  o contrato 404/403/401.
- Todo erro público deve seguir `ProblemDetails` conforme RFC 9457 e o contrato
  OpenAPI publicado.
- Nenhum caso do MVP executa scripts, pipelines, testes ou requisições externas
  arbitrárias.
- O desenvolvimento local preserva o proxy do CRA. Chamadas diretas do browser
  à API usam allowlist CORS explícita por ambiente, sem wildcard.
- PlatformAdmin e EditorialAdmin cumprem MFA antes de habilitar o staging;
  direção selecionada: TOTP com códigos de recuperação de uso único e sem
  SMS, sujeito à compatibilidade com o provedor de identidade.
- A nova identidade não aceita contas, hashes nem tokens do catálogo legado;
  concessões administrativas não são feitas pelo signup público.
- Recuperação comum usa endereço verificado sem revelar a existência da conta;
  reset administrativo de MFA requer dupla verificação e auditoria. Tentativas
  suspeitas acionam rate limiting/bloqueio temporário, sem downgrade de papel.
- Antes da validação compartilhada, backups automáticos e restauração testada
  são obrigatórios.

## MVP

### TestCase Library

- permite criar, revisar e publicar casos;
- exige um ou mais passos ordenados e resultado esperado observável;
- permite relacionar erros, dados e schemas;
- mantém histórico de versões.

### Error Atlas

- diferencia causa confirmada de causa provável;
- registra evidências;
- registra versões afetadas;
- permite relacionar soluções e recursos.

### SchemaVault

- valida versões de especificação declaradas como suportadas;
- rejeita conteúdo estruturalmente inválido com erro documentado;
- registra origem e licença;
- relaciona schemas com recursos do catálogo.

## Evidência de aceite

Os critérios devem ser cobertos por testes de domínio/API e de contrato,
incluindo acesso público somente a conteúdo publicado, negação de acesso fora
do escopo, bloqueio de conflito de autoria e publicação/versionamento após
aprovação válida.

## Metas quantitativas pendentes

Latência, throughput, concorrência, disponibilidade e escala de busca serão
definidos depois de conhecer o perfil de carga e o hosting, antes da aprovação
para produção. Não há metas numéricas aprovadas nesta fase.

## Critérios de contrato em revisão

Os pontos abaixo refletem propostas ainda não aprovadas; só viram critérios
normativos depois da revisão do contrato:

- DTOs usam IDs opacos e nunca aceitam do cliente estados editoriais,
  disponibilidade ou identidade de contribuidores;
- casos de teste têm ao menos um passo ordenado, ação e resultado esperado
  observável; a escala candidata de prioridade P0–P3 requer aprovação;
- paginação usa os limites candidatos de `page` e `pageSize`, rejeita valores
  fora do intervalo e indica `hasNext` sem exigir contagem total;
- edição concorrente de rascunho exige `If-Match`; revisão desatualizada não
  sobrescreve conteúdo e retorna `412`;
- submissões não publicam sem procedência exigida pela política editorial, e
  a API não faz requisições automáticas às URLs de fonte;
- cadastro e solicitação de redefinição não revelam se uma conta existe; erros
  de login não distinguem conta inválida, não verificada ou indisponível;
- operações com rate limit retornam `429` e, quando aplicável, `Retry-After`;
- categorias públicas são somente as marcadas como publicáveis; a regra e o
  campo de visibilidade ainda precisam ser definidos;
- se o BFF for aprovado, tokens de acesso/renovação permanecem no servidor,
  cookie de sessão segue atributos aprovados e operações mutáveis têm proteção
  CSRF;
- se refresh rotativo for aprovado, tokens são de uso único e reutilização
  revoga a família de sessão;
- erros de validação, transição e autorização mantêm os status e formatos
  RFC 9457 definidos no contrato final.
