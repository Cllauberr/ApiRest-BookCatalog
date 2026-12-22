# TESTALUME | Portões de qualidade

**Status:** proposta

## Gate pré-implementação

- auditoria e revisão arquitetural concluídas;
- plano aprovado explicitamente;
- modelo de domínio e contrato da primeira fatia aprovados;
- política de sessão/identidade e segurança definida;
- dependências de dados, privacidade e rollback registradas;
- não iniciar código, migrations ou alteração de autenticação antes de cumprir
  esses itens.

## Gate de código

- build sem erros;
- erros e warnings críticos tratados;
- testes unitários aprovados;
- testes de integração aprovados;
- linters aprovados;
- análise de segurança revisada.

## Gate de API

- OpenAPI válido;
- contratos gerados;
- compatibilidade com cliente;
- erros padronizados;
- autorização aplicada;
- integração revisada.

## Gate de Frontend

- testes E2E aprovados;
- navegabilidade por teclado;
- contraste revisado;
- metadados definidos;
- estados de erro implementados;
- experiência móvel validada.

## Gate de migração

- backup aprovado;
- restore testado;
- contagens validadas;
- amostras aprovadas;
- rollback ensaiado;
- homologação formal.

## Gate de staging compartilhado

- provedor, região, custo, operação e rollback aprovados;
- target framework ainda suportado e SDK/runtime de CI/hosting no último patch
  suportado;
- HTTPS e isolamento entre ambientes;
- banco separado e dados exclusivamente sintéticos;
- secret store configurado sem segredos versionados;
- MFA administrativa habilitada e recuperação testada;
- CORS allowlist validada se houver chamadas diretas do browser;
- backups automáticos e restauração verificada;
- políticas de retenção e responsáveis definidos.
