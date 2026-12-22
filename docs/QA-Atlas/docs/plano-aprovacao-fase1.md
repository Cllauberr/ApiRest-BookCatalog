# TESTALUME | Plano da Fase 1 para aprovação

**Status histórico:** incrementos 0 a 6 foram implementados na versão separada.
O plano não recebeu aprovação explícita.

A anotação anterior tratou indevidamente uma orientação genérica para continuar
como aprovação integral deste plano. Gates de staging e produção continuam
fechados.

## Desvios e lacunas na implementação

- o cadastro pede só o e-mail; a senha é definida na confirmação, para que
  ninguém registre a conta de outra pessoa com uma senha própria;
- `GET` de categorias ganhou `includeUnpublished` para a administração;
- categoria não publicável também retira seus recursos do catálogo público;
- passos e fontes são gravados como documento JSON por versão, não em tabelas;
- recursos arquivados não têm listagem na interface para restauração;
- o CI do backend e da web passou em 22/12/2026, no branch `testalume` de
  `Cllauberr/ApiRest-BookCatalog`.

## Alcance originalmente proposto

O plano propunha implementar os incrementos abaixo **somente no ambiente
local**, incluindo código, novas migrations no banco local e a nova
autenticação. Não havia proposta de autorizar staging, produção, importação
do SQLite ou publicação do repositório.

## Mudança proposta na ordem dos gates

[dependencies.md](backlog/dependencies.md) coloca privacidade/retenção e
staging antes de qualquer código. Recomenda-se que eles bloqueiem apenas o
ambiente compartilhado e a produção, pois o desenvolvimento local usa dados
sintéticos. Assim, para começar bastam os gates de domínio/API, identidade e
este plano. A ordem atual vale até essa mudança ser aprovada.

## Decisões recomendadas

| # | Tema | Recomendação |
|---|---|---|
| 1 | Primeira fatia | TestCase Library conforme o [OpenAPI 0.7](../../../contracts/testalume-api-v1.draft.yaml), com prioridades P0–P3 e os limites do rascunho |
| 2 | Procedência | `origin=External` exige fonte; conteúdo original não exige |
| 3 | Categorias | Pública somente com `isPublishable=true`, mesmo sem recursos |
| 4 | Versões | No máximo uma versão aberta (`Draft` ou `InReview`) por recurso |
| 5 | Coautoria | Modelar desde o início; adiar a tela e a rota para convidar coautor |
| 6 | Concessão de papéis | Script administrativo auditado na primeira fatia, sem rotas HTTP |
| 7 | Atribuição de revisor | Qualquer Reviewer do módulo atende a fila, sem atribuição individual |
| 8 | Sessão | Next.js como BFF; access token de 15 minutos; refresh rotativo com limite de 8 horas |
| 9 | Senha e bloqueio | Mínimo de 12 caracteres; bloqueio de 5 minutos após 5 falhas |
| 10 | E-mail local | Entrega simulada em arquivo ou log de desenvolvimento; provedor real antes do staging |
| 11 | Apelação | Prazo de 30 dias; uma apelação aceita é recusada com `409` se já houver outra versão aberta |

Os valores de 8 a 11 são escolhas de partida, não requisitos verificados.

A decisão 5 adia parte de uma regra já aprovada (autor e coautores): convidar
uma pessoa exige identificá-la sem expor e-mail nem permitir enumeração de
contas, e esse fluxo ainda não foi desenhado. A decisão 7 dispensa, nesta fatia,
a permissão `review.queue.manage`.

## Incrementos

| # | Entrega | Pronto quando |
|---|---|---|
| 0 | Chave JWT em User Secrets, runtime .NET atualizado e primeiro commit | Nenhum segredo versionado; build e testes atuais passam |
| 1 | Base modular, `ProblemDetails`, paginação e testes com PostgreSQL | Testes de integração executam localmente e no CI |
| 2 | ASP.NET Core Identity, sessão, MFA e autorização por escopo | Testes negativos de permissão, conflito e enumeração passam |
| 3 | Categorias, recurso e rascunhos | Criação e edição com `ETag` atendem ao contrato |
| 4 | Submissão, revisão, publicação e leitura pública | Só a versão publicada vigente de recurso ativo é pública |
| 5 | Apelação, arquivamento e bloqueio emergencial | Transições inválidas respondem `409`; histórico preservado |
| 6 | Telas Next.js da TestCase Library | Fluxo ponta a ponta passa no Playwright; CRA preservado |

Os endpoints legados de livros e usuários são retirados no incremento 2 ou
depois, sem migrar contas. SchemaVault, pesquisa avançada, relações e Error
Atlas ficam para depois desta fatia.

## Depende de informação sua, antes do staging

- países dos usuários e responsável pela revisão jurídica (se houver usuários
  no Brasil, considerar a LGPD);
- provedor de hospedagem e teto mensal;
- provedor de envio de e-mail.

## Como aprovar

Responda `aprovo o plano` ou indique os números que quer ajustar. Informe
também se aceita a mudança na ordem dos gates.
