# TESTALUME

**Quality Engineering Knowledge Hub**

Monorepo inicial com aplicações independentes.

## Estrutura

- `web/`: aplicação Next.js (TypeScript e Tailwind), atual.
- `backend/`: API ASP.NET Core .NET 10; PostgreSQL é o único provider de runtime.
- `contracts/`: contrato OpenAPI.
- `frontend/`: React legado, preservado só como referência; não funciona com a API nova.
- `docs/`: documentação de produto, arquitetura e auditoria.
- `.github/workflows/`: CI do backend, do contrato e da web.

## Estado

A primeira fatia (TestCase Library) está implementada **somente para uso
local**. Como executar: [backend](backend/README.md) e [web](web/README.md).

- A chave JWT e a connection string ficam em User Secrets, nunca em arquivos versionados.
- Não há staging: hospedagem, e-mail, privacidade e retenção continuam pendentes.
- O SQLite legado foi preservado; não há importação automática, e contas e hashes não são migrados.
- Migrations são aplicadas explicitamente, não na inicialização da API.
- .NET 10 foi mantido para o MVP.

## Fluxos independentes

- Frontend: build, testes e deploy próprios.
- Backend: build, testes e deploy próprios.
- Contratos: validação independente.
- Documentação: revisão independente.
