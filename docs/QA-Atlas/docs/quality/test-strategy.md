# TESTALUME | Estratégia de testes

**Status:** proposta

## Backend

- testes unitários de domínio e aplicação;
- testes de integração com banco temporário;
- testes de controllers/API;
- testes de autenticação e autorização;
- testes que diferenciam `review.request-changes`, `review.approve` e
  `review.reject` e `appeal.decide`, incluindo negação sem permissão específica;
- testes de exigência de MFA para PlatformAdmin/EditorialAdmin, códigos de
  recuperação de uso único e trilha de recuperação administrativa;
- testes de não enumeração na recuperação, rate limiting/bloqueio temporário e
  ausência de downgrade automático de privilégios;
- testes de acesso público somente a versões publicadas, escopo e conflito de
  autoria;
- testes de autoria principal/coautoria, congelamento na submissão e bloqueio
  de decisão para qualquer colaborador da versão;
- testes de transição editorial: aprovação válida publica nova versão e
  preserva a versão vigente anterior durante a transição;
- testes de máquina de estados independente para versão e disponibilidade do
  recurso, incluindo a regra de publicação pública;
- testes de imutabilidade dos eventos de auditoria e leitura restrita por
  papel/escopo;
- testes de arquivamento sem exclusão do histórico e de elegibilidade,
  cardinalidade, decisor independente e efeitos de apelação (sem publicação
  automática; restauração condicionada a bloqueio emergencial);
- testes de validação de comentários obrigatórios por decisão e de rejeição de
  conteúdo sensível proibido;
- testes de migration;
- testes de integridade;
- testes de contrato OpenAPI;
- testes de validação de DTOs e união discriminada por módulo, incluindo
  rejeição de payload inválido e dos campos de estado/identidade não aceitos;
- testes de TestCaseDetails com lista vazia, ordem duplicada/não sequencial,
  ação vazia e resultado esperado ausente ou em branco;
- testes de limites de campos e corpo nos valores aprovados, cobrindo o máximo
  permitido e um valor acima do limite;
- testes de paginação para defaults, limites, valores inválidos, última página
  e indicação de `hasNext` sem cálculo de total;
- testes de concorrência otimista em rascunhos: `If-Match` ausente, atual,
  desatualizado, wildcard recusado e estado já submetido;
- testes de procedência: obrigatoriedade conforme política aprovada, retenção
  das informações de consulta/licença e nenhuma requisição de rede automática
  para URLs submetidas;
- testes da semântica HTTP aprovada por rota, incluindo `201` com `Location`,
  `204`, `401`, `403`/`404`, `409` e `429` com `Retry-After` quando aplicável;
- testes de não enumeração em cadastro/verificação/redefinição e resposta
  genérica para credenciais inválidas;
- se aprovado o BFF, testes de que access/refresh tokens nunca chegam ao
  JavaScript do browser, cookie com atributos acordados e proteção CSRF;
- se aprovado refresh rotativo, teste de uso único, detecção de reutilização e
  revogação da família de sessão;
- testes de visibilidade da taxonomia: somente categorias explicitamente
  publicáveis aparecem na rota pública;
- testes de limites e sanitização para strings, paginação e payloads conforme
  valores definidos no contrato final;
- testes de segurança;
- testes de desempenho com carga conhecida.

## Frontend

- testes unitários de componentes;
- testes de renderização;
- testes de hooks e serviços;
- testes de navegação;
- testes E2E com Playwright;
- testes de acessibilidade;
- testes responsivos;
- testes de estados loading, vazio e erro.

## Cruzado

- compatibilidade OpenAPI;
- contrato de autenticação;
- CORS: confirmar origin allowlisted e rejeitar origin não autorizada; validar
  preflight e headers necessários sem permitir wildcard quando houver chamada
  direta do browser à API; para BFF same-origin, validar fluxo e CSRF;
- paginação;
- filtros;
- erros `ProblemDetails` conforme RFC 9457;
- formato `application/problem+json`, extensões aprovadas, correlação por
  traceId e ausência de stack traces/segredos em erros;
- respostas indistinguíveis para recurso inexistente e recurso oculto, sem
  acesso não autorizado a conteúdo;
- não exposição de dados pessoais em respostas públicas e administrativas fora
  do escopo autorizado;
- SEO de páginas públicas;
- geração e atualização de cliente TypeScript.

## Dados

Todos os dados de teste devem ser sintéticos.
Não utilizar dados reais de clientes, credenciais, documentos pessoais ou exemplos vazados.
