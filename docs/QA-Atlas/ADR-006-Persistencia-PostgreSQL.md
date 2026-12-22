# ADR-006: PostgreSQL como banco-alvo

**Status:** aprovado; adoção em andamento
**Data:** 17 de dezembro de 2026

## Decisão

Adotar PostgreSQL como único provider de runtime do backend TESTALUME. A API exigirá uma connection string fornecida fora dos arquivos versionados, por User Secrets no desenvolvimento e pelo secret store do provedor nos ambientes compartilhados, com injeção por ambiente.

O banco SQLite legado permanece preservado como arquivo e não será usado pelo backend TESTALUME. Não haverá importação automática de livros, categorias, contas ou hashes. Se algum conteúdo for considerado útil, deverá ser reclassificado no domínio aprovado, passar por mapping campo-a-campo, backup verificado e autorização explícita antes de eventual reintrodução. Contas e hashes legados não serão migrados por esta estratégia.

Migrations devem ser geradas e aplicadas explicitamente. A API não deve aplicar alterações de schema automaticamente no startup.

## Estado da adoção

- provider PostgreSQL configurado para todos os ambientes;
- `Development` usa SSL `Prefer`; os demais ambientes exigem SSL;
- SSL do servidor local foi adiado; a instância local não oferece SSL;
- connection string de desenvolvimento configurada via User Secrets em `ConnectionStrings:DefaultConnection`, fora do repositório;
- segredos de CI/hosting devem vir do secret store do provedor, sem valores versionados nem fallback inseguro;
- migration inicial PostgreSQL gerada e revisada sem seeds do catálogo legado;
- banco local `testalume` criado e conectado;
- migration inicial aplicada no banco local, criando `Authors`, `Categories`, `Users` e `Products`;
- dados do SQLite permanecem preservados e não foram importados;
- a conexão registrada no pgAdmin usa SSL `prefer`.
- desenvolvimento permanece local nesta fase; provedor e configuração de
  staging serão definidos antes da validação compartilhada.

## Condições para promover alterações a ambientes compartilhados

- mapping campo-a-campo aprovado;
- escopo seletivo dos dados SQLite, mapping campo-a-campo e critérios de validação aprovados; nenhuma importação sem backup verificado e autorização explícita;
- banco-alvo/homologação definido (o banco `postgres` de manutenção não deve ser assumido como banco da aplicação);
- migrations revisadas;
- testes de integração preparados;
- plano de rollback aprovado.
