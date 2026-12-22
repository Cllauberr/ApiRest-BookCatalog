# TESTALUME | Contrato REST e OpenAPI

**Versão:** 0.6
**Status:** convenções-base aprovadas; rotas e shapes de DTO candidatos para revisão; contrato executável e implementação pendentes

## Transporte

- HTTPS;
- REST sobre JSON;
- OpenAPI como contrato de desenvolvimento e integracao;
- DTOs separados dos modelos de dominio;
- não aceitar nomes de papéis, permissões ou escopos enviados pelo cliente como
  prova de autoridade;
- IDs públicos serão opacos e representados como `string`; o formato não
  expõe nem fixa a chave interna do banco.
- Prefixo versionado `/api/v1` para os recursos do novo domínio; os endpoints
  legados permanecem fora deste contrato.

## Convenções aprovadas para planejamento

- Listas usam `page` e `pageSize`, com limite máximo aplicado pelo Backend; o
  detalhe candidato está abaixo e ainda requer revisão final.
- filtros e ordenacao explicitados por endpoint;
- respostas de erro `ProblemDetails` conforme RFC 9457;
- status HTTP semantico;
- `201 Created` com header `Location` para o recurso criado;
- `204 No Content` para exclusoes bem-sucedidas;
- `401 Unauthorized` para identidade ausente ou invalida;
- `403 Forbidden` para ausencia de autorizacao;
- `404 Not Found` para recurso inexistente ou cuja existência deva ser ocultada;
- `409 Conflict` para conflito de estado;
- `412 Precondition Failed` quando `If-Match` não corresponder ao rascunho atual;
- `428 Precondition Required` quando uma atualização concorrente exigir
  `If-Match` e o header estiver ausente;
- `429 Too Many Requests` para operações limitadas, com `Retry-After` quando
  aplicável;
- `422 Unprocessable Entity` apenas para falhas semanticas formalmente especificadas.

## Recursos compartilhados

Principais grupos de API esperados:

```text
/api/v1/identity
/api/v1/resources
/api/v1/taxonomies
/api/v1/search
/api/v1/relationships
/api/v1/versions
/api/v1/sources
/api/v1/moderation
/api/v1/favorites
/api/v1/collections
/api/v1/feedback
```

Os grupos são indicativos; nomes finais, endpoints e schemas dependem do
inventário e do contrato detalhado do novo domínio. Não reaproveitar
automaticamente os controllers legados de `Authentication`, `Category` e
`Product`.

### Paginação candidata

- `page` começa em 1; valor ausente usa 1 e valor menor que 1 retorna `400`.
- `pageSize` usa 20 por padrão, aceita de 1 a 100; valores fora do intervalo
  retornam `400`, sem correção silenciosa.
- Resposta de lista: `{ "items": [], "page": 1, "pageSize": 20, "hasNext": false }`.
- `hasNext` é calculado buscando no máximo um registro adicional; não retornar
  `totalCount` no MVP evita uma contagem potencialmente cara em cada consulta.
- Ordenação e filtros são allowlists específicas por endpoint; nunca aceitar
  nomes de coluna ou expressões arbitrárias do cliente.
- Paginação por offset é suficiente para o escopo inicial; considerar cursor
  somente se métricas de carga mostrarem degradação.

Esses defaults são uma proposta pragmática para revisão, não metas de
desempenho nem contrato aprovado.

### Concorrência de edição candidata

`PUT /api/v1/resources/{resourceId}/versions/{versionNumber}` exige o `ETag`
forte mais recente no header `If-Match`; leituras autorizadas do rascunho
retornam esse `ETag`, e atualização aceita retorna o novo valor. Não aceitar
`If-Match: *`. Ausência do header retorna `428`, revisão desatualizada retorna
`412`, e tentativa de editar versão fora de `Draft` retorna `409`. O corpo de
atualização não carrega contador de revisão controlado pelo cliente. Essa
proposta evita sobrescrita silenciosa quando há mais de um colaborador
autorizado a editar o rascunho.

## Rotas candidatas da primeira fatia

Os paths abaixo são propostas de planejamento para catálogo e moderação, não
endpoints aprovados para implementação. Request/response DTOs, filtros exatos,
headers, códigos de erro por rota e autorização OpenAPI ainda precisam ser
definidos.

| Operação | Path candidato | Sucesso esperado | Autorização principal |
|---|---|---|---|
| Pesquisar catálogo público | `GET /api/v1/resources` | `200 OK`, lista paginada | Público; somente recursos `Active` e versões `Published` |
| Ler recurso público | `GET /api/v1/resources/{resourceId}` | `200 OK` | Público; ocultos/inexistentes respondem `404` |
| Criar recurso e rascunho inicial | `POST /api/v1/resources` | `201 Created` + `Location` | `resource.create`, grant Contributor no módulo |
| Criar rascunho de nova versão | `POST /api/v1/resources/{resourceId}/versions` | `201 Created` + `Location` | `resource.create`, autoria/escopo do Contributor |
| Editar versão em rascunho | `PUT /api/v1/resources/{resourceId}/versions/{versionNumber}` | `200 OK` | `resource.edit.own`, autor/coautor autorizado, estado `Draft` |
| Submeter versão | `POST /api/v1/resources/{resourceId}/versions/{versionNumber}/submissions` | `201 Created` + `Location` | `resource.submit`; congelar versão e coautoria |
| Consultar fila editorial | `GET /api/v1/moderation/queue` | `200 OK`, lista paginada | `review.queue.read`, escopo/fila atribuída |
| Consultar submissão | `GET /api/v1/moderation/submissions/{submissionId}` | `200 OK` | `resource.read.draft`, escopo e conflito |
| Solicitar alterações | `POST /api/v1/moderation/submissions/{submissionId}/request-changes` | `200 OK` | `review.request-changes`; comentário acionável |
| Aprovar/publicar | `POST /api/v1/moderation/submissions/{submissionId}/approve` | `200 OK` | `review.approve`; publicação atômica |
| Rejeitar | `POST /api/v1/moderation/submissions/{submissionId}/reject` | `200 OK` | `review.reject`; justificativa obrigatória |
| Abrir apelação | `POST /api/v1/moderation/submissions/{submissionId}/appeals` | `201 Created` + `Location` | Submitter/coautor, decisão final elegível, limite de uma |
| Decidir apelação | `POST /api/v1/moderation/appeals/{appealId}/decision` | `200 OK` | `appeal.decide`; pessoa diferente e sem conflito |
| Listar categorias do módulo | `GET /api/v1/taxonomies/{moduleKey}/categories` | `200 OK` | Visibilidade pública proposta para categorias publicáveis; visão administrativa por escopo |
| Criar categoria no módulo | `POST /api/v1/taxonomies/{moduleKey}/categories` | `201 Created` + `Location` | `taxonomy.manage`, EditorialAdmin do módulo |

As operações de mudança editorial usam `POST` para representar decisões/
transições explícitas; seus handlers devem validar estado atual e permissões
distintas, sem aceitar um campo genérico de status que permita transições
arbitrárias. Grants administrativos, relações, fontes, favoritos, coleções e
feedback ficam fora desta primeira fatia até seus contratos específicos serem
detalhados. As rotas de identidade candidatas estão registradas adiante, mas
não fazem parte da fatia de catálogo/moderação.

## Shapes de DTO candidatos para revisão

Os shapes abaixo concretizam a proposta da primeira fatia sem definir entidades
internas, tipos SQL ou migrations. IDs são strings opacas; enums são strings;
datas são timestamps RFC 3339 em UTC. Nenhuma resposta pública inclui e-mail,
IDs, nomes públicos ou outros dados pessoais de contribuidores. Atribuição
pública de autoria fica desativada por padrão no MVP; só poderá ser exposta
após política de perfil e consentimento explícito. O Backend continua sendo a
autoridade para escopo, estado e conflito de autoria.

### Leitura pública

`ResourceListItemResponse` e `ResourceResponse` compartilham os campos:

| Campo | Tipo proposto | Observação |
|---|---|---|
| `resourceId` | `string` | ID opaco, atribuído pelo servidor |
| `moduleKey` | `string` | Vocabulário final ainda precisa ser fechado |
| `category` | objeto `{ categoryId, name, slug }` | Somente categoria visível no contexto público |
| `version` | objeto `{ number, title, slug, summary, language, updatedAt }` | Sempre a versão publicada vigente em recurso `Active` |

`ResourceResponse` adiciona `details`, um objeto discriminado por módulo, e
projeções aplicáveis de fontes, tags e relações. Os shapes dessas projeções,
datas de verificação/revisão e o schema de cada módulo ainda precisam ser
fechados. A proposta inicial de TestCase Library está abaixo. A listagem não
retorna rascunhos, submissões, contribuidores nem estado administrativo de
disponibilidade.

### Escrita e versionamento

`CreateResourceRequest`:

```json
{
  "moduleKey": "test-case-library",
  "categoryId": "opaque-category-id",
  "initialVersion": {
    "title": "Validação de exemplo",
    "summary": "Resumo curto do caso",
    "language": "pt-BR",
    "origin": "Original",
    "aiAssisted": false,
    "details": {
      "kind": "test-case",
      "preconditions": [],
      "steps": [
        {
          "order": 1,
          "action": "Abrir a página inicial",
          "expectedResult": "A página inicial é exibida"
        }
      ],
      "priority": "P2"
    }
  }
}
```

`moduleKey`, os valores de `kind`, a linguagem e a obrigatoriedade de `summary`
são candidatos, não vocabulários aprovados. `origin` (`Original` ou `External`)
define se a submissão exige fonte, e `aiAssisted` identifica conteúdo assistido
por IA. Para a TestCase Library, o shape considera pré-condições opcionais, ao menos um
passo ordenado e resultado esperado observável. Formatos de Error Atlas e
SchemaVault ainda não estão definidos; não aceitar payloads arbitrários para
contornar os schemas tipados pendentes.

Regras candidatas para `TestCaseDetails`:

- `preconditions` é uma lista opcional de condições textuais;
- `steps` exige ao menos um item; cada item tem `order` único e sequencial a
  partir de 1, `action` não vazia e `expectedResult` observável;
- `priority` usa inicialmente `P0` (bloqueador), `P1` (alta), `P2` (normal) ou
  `P3` (baixa); revisar o vocabulário com o fluxo editorial antes de aprovação;
- o contrato não aceita comandos, scripts ou campos que executem o caso;
- dados de teste, fixtures, ambiente e links para erros/schemas não são
  embutidos como payloads livres; sua relação usa recursos tipados quando os
  tipos de relação forem aprovados.

`sources` pertence à versão e contém registros de procedência, não links que a
API busca automaticamente. Shape candidato: `url`, `title`, `publisher`,
`author`, `accessedAt`, `sourceVersion` e `license`; obrigatoriedade por campo
e critérios para exigir ao menos uma fonte dependem de política editorial/
licenças. A API não deve dereferenciar a URL durante escrita ou leitura.
Regras de procedência exigidas para publicação precisam ser fechadas antes de
implementar submissão.

Limites candidatos para o primeiro módulo (caracteres Unicode):

| Campo | Limite proposto |
|---|---:|
| `title` | 1–200 |
| `summary` | até 2.000 |
| `preconditions` | até 25 itens, 1.000 cada |
| `steps` | 1–100 |
| `action`, `expectedResult` | 1–2.000 cada |
| `sources` | até 20 |
| `source.url` | até 2.048 |
| `source.title`, `publisher`, `author` | até 200 cada |
| `source.sourceVersion`, `license` | até 200 cada |
| Corpo JSON de TestCase create/update | até 128 KiB |

`language` deve ser uma tag BCP 47 válida; lista de idiomas habilitados,
comprimentos definitivos e demais limites ainda exigem revisão. Os limites são
propostas iniciais a validar com exemplos reais sintéticos e testes de UX antes
da aprovação do contrato.

`CreateVersionRequest` usa os mesmos campos da versão inicial, exceto
`moduleKey` e `categoryId`, que pertencem ao recurso. Se mudar categoria deve
criar nova versão ou evento próprio permanece pendente. `UpdateDraftRequest`
usa o mesmo shape da versão e substitui apenas uma versão em `Draft`; não aceita
`status`, `publishedAt`, contribuidores nem IDs definidos pelo cliente.

`SubmissionResponse` candidato:

```json
{
  "submissionId": "opaque-submission-id",
  "resourceId": "opaque-resource-id",
  "versionNumber": 1,
  "versionStatus": "InReview",
  "submittedAt": "2026-12-18T16:00:00Z"
}
```

### Moderação

- `ModerationQueueItemResponse`: `submissionId`, `resourceId`, `moduleKey`,
  `versionNumber`, `title` e `submittedAt`. Não inclui e-mail nem informação
  pessoal do submitter.
- `ModerationSubmissionResponse`: inclui a versão submetida e referências
  opacas de contribuidores necessárias à verificação de conflito; somente
  atores autorizados podem obtê-la. A API calcula e valida conflito no
  servidor, sem confiar em decisão do Frontend.
- `RequestChangesRequest`: `{ "comment": "..." }`, comentário acionável
  obrigatório.
- `ApproveSubmissionRequest`: `{ "comment": "..." }`, corpo opcional; comentário
  pode ser omitido.
- `RejectSubmissionRequest`: `{ "justification": "..." }`, justificativa
  obrigatória.
- `ReviewDecisionResponse`: `submissionId`, `decision`,
  `resultingVersionStatus` e `decidedAt`; a resposta não substitui o histórico
  append-only.
- `AppealRequest`: `{ "justification": "..." }`; uma apelação por decisão final
  elegível, aberta pelo submitter/coautor.
- `AppealDecisionRequest`: `{ "decision": "Accepted", "reason": "..." }`, com
  `decision` restrito a `Accepted` ou `Denied`; decisor distinto e sem conflito.
  Aceitar não publica automaticamente.

Comprimentos máximos, formatos de slug, regras de sanitização e limite de
`pageSize` ainda precisam ser medidos/fechados. Transições inválidas retornam
`409 Conflict`; validação sintática ou de campo retorna `400 Bad Request`;
erros seguem `ProblemDetails` RFC 9457.

### Visibilidade de taxonomia proposta

Para a rota pública de categorias, retornar somente categorias explicitamente
marcadas como publicáveis em módulo ativo; não expor estados nem metadados
administrativos. A administração usa uma visão protegida por `taxonomy.manage`
e escopo. O campo/regra de visibilidade da categoria ainda precisa ser
definido, assim como o tratamento de categorias publicáveis sem recursos
publicados. A proposta requer aprovação de produto.

### Identidade — rotas candidatas, fora da primeira fatia

| Operação | Path candidato | Observação |
|---|---|---|
| Registrar conta | `POST /api/v1/identity/registrations` | `202 Accepted`; conta sem papel editorial até verificar o e-mail; resposta genérica |
| Confirmar e-mail | `POST /api/v1/identity/email-verifications/confirmations` | `204 No Content`; token de uso único |
| Iniciar sessão | `POST /api/v1/identity/sessions` | `200 OK` apenas para o BFF; credenciais novas, sem JWT legado |
| Renovar sessão | `POST /api/v1/identity/sessions/current/refresh` | Candidato condicional; rotação de refresh token, chamada somente pelo BFF |
| Consultar identidade atual | `GET /api/v1/identity/me` | `200 OK`; exige sessão válida |
| Encerrar sessão atual | `DELETE /api/v1/identity/sessions/current` | `204 No Content`; revogar sessão/token atual |
| Solicitar redefinição de senha | `POST /api/v1/identity/password-resets` | `202 Accepted`; resposta genérica, sem revelar existência da conta |
| Confirmar redefinição de senha | `POST /api/v1/identity/password-resets/confirmations` | `204 No Content`; token de uso único |

Semântica de identidade candidata:

- Cadastro e solicitação de redefinição respondem de forma indistinguível para
  conta inexistente, existente ou já verificada; não confirmar envio nem
  revelar estado da conta.
- Login retorna erro genérico `401 Unauthorized` para credencial inválida,
  conta não verificada ou conta indisponível. A resposta não distingue qual
  condição ocorreu.
- Tokens de verificação e redefinição são de uso único, expiram e não são
  registrados em logs. Respostas inválidas/expiradas não revelam a existência
  da conta.
- Operações de autenticação podem retornar `429 Too Many Requests`; limites
  quantitativos, janela, chaveamento por conta/IP e duração de bloqueio devem
  ser aprovados e testados antes da implementação.
- `POST /identity/sessions` entrega credenciais de acesso somente ao BFF por
  canal servidor-servidor. O BFF não encaminha access/refresh tokens ao
  navegador; formato, expiração, renovação, rotação e revogação precisam ser
  definidos em conjunto com o armazenamento da sessão.
- Se renovação for aprovada, usar refresh token rotativo, de uso único, mantido
  exclusivamente no armazenamento server-side do BFF; detectar reutilização e
  revogar a família de sessão. A API de refresh nunca será chamada diretamente
  pelo browser.
- Não incluir login de terceiros nem compatibilidade com usuários, hashes ou
  JWTs legados.

Políticas de autorização candidatas para identidade:

| Operações | Acesso |
|---|---|
| Registrar, verificar e-mail, iniciar sessão e solicitar/confirmar redefinição | Anônimas, limitadas por rate limiting; não dependem de papel armazenado |
| Consultar identidade atual, renovar e encerrar sessão | Identidade autenticada; limitar a ação à sessão atual |
| Administrar contas ou recuperar MFA administrativa | `identity.account.manage`, MFA e auditoria; DTOs/paths próprios ainda pendentes |

O fluxo administrativo de TOTP, confirmação de MFA no login, códigos de
recuperação e recuperação emergencial precisa de contrato separado antes do
staging. A API não deve considerar autenticação completa para PlatformAdmin ou
EditorialAdmin até satisfazer o fator exigido.

Recomendação de sessão para revisão: Next.js atua como BFF; o navegador mantém
somente cookie de sessão `HttpOnly`, `Secure`, `SameSite` explícito e proteção
CSRF para operações mutáveis. O BFF guarda o token de acesso fora do JavaScript
do navegador e chama a API por canal servidor-servidor; a resposta de sessão da
API não deve ser encaminhada ao browser com o token de acesso. Isso evita
repetir o `localStorage` legado e reduz exposição a XSS, mas exige política de
expiração, revogação, armazenamento de sessão compartilhado e topologia de
domínio compatível. A recomendação não está aprovada; endpoints de MFA,
limites de tentativas, recuperação emergencial e o contrato final de sessão
permanecem gates antes da implementação.

## Contratos transversais

Todo recurso pesquisavel deve separar:

- metadados comuns;
- detalhes tipados do modulo;
- estado editorial;
- visibilidade;
- versao atual;
- fontes e evidencias;
- tags e tecnicas;
- relacoes;
- data de verificacao;
- data da proxima revisao.

## Seguranca do contrato

- Nao aceitar segredos em payloads publicos;
- limitar tamanho e profundidade de payload;
- tratar erros sem vazamento de excecoes internas;
- aplicar autorizacao por recurso;
- evitar consultas arbitrarias a APIs externas;
- aplicar paginacao e limites;
- definir `Correlated-Id` ou identificador equivalente de rastreamento;
- versionar alteracoes incompatíveis da API.

### Erros `ProblemDetails` candidatos

Todas as respostas de erro usam `application/problem+json` conforme RFC 9457.
Extensões candidatas:

```json
{
  "type": "about:blank",
  "title": "Validation failed",
  "status": 400,
  "detail": "One or more fields are invalid.",
  "instance": "/api/v1/resources",
  "code": "validation_error",
  "traceId": "opaque-request-id",
  "errors": {
    "initialVersion.title": ["The field is required."]
  }
}
```

`code`, `traceId` e `errors` são extensões a aprovar; `errors` usa nomes de
campo JSON e mensagens seguras, sem valores enviados pelo usuário. Não retornar
stack traces, detalhes de banco, tokens, e-mails ou conteúdo protegido. Para
recurso inexistente e recurso oculto, usar mesmo status e formato público
`404`; para recurso conhecido sem autorização, `403`. `traceId` deve
correlacionar com logs internos sem incorporar dados pessoais.

## Integração gerada com o Frontend

O Backend deve publicar um documento OpenAPI válido e versionado.
No processo de build ou CI do Frontend, o sistema poderá gerar tipos e clientes TypeScript.

O objetivo é detectar incompatibilidades quando:

- um endpoint for removido ou renomeado;
- um DTO mudar de forma incompatível;
- um campo obrigatório deixar de existir;
- o formato de uma resposta ou erro mudar;
- o contrato de autenticação mudar.

Se a geração automática não estiver disponível no início, os clientes serão inicialmente gerenciados manualmente, mas o OpenAPI continua sendo a referência do contrato.

## Pendências para aprovação do contrato

- fechar enumerações, tamanhos, limites de payload, slug e idioma;
- aprovar o schema de procedência e quando uma fonte é obrigatória;
- aprovar o schema de TestCase e definir detalhes de Error Atlas/SchemaVault
  antes de expor endpoints para esses módulos;
- decidir visibilidade de categorias e tratamento de categorias sem recurso
  publicado;
- aprovar o modelo BFF/sessão, MFA, renovação/revogação e rate limits;
- validar concorrência por `ETag`/`If-Match`, paginação e filtros por rota;
- cruzar cada endpoint com permissão, escopo, conflito, estado e status HTTP;
- definir prazo/SLA editorial e políticas de retenção que afetam respostas e
  histórico.

## Gate

O inventário read-only foi concluído. O rascunho
[OpenAPI 0.7](../../contracts/testalume-api-v1.draft.yaml) passa na validação
estrutural e acrescenta rotas que faltavam nas tabelas acima (leitura de
rascunho, contribuições próprias, fila de apelações, disponibilidade, edição de
categoria e MFA). Onde houver divergência, revisar o rascunho. Ele não está
aprovado; as decisões em aberto estão no
[plano para aprovação](docs/plano-aprovacao-fase1.md). Este documento não
autoriza alterações à API atual.
