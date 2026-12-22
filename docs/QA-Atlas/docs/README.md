# TESTALUME | Auditoria da Fase 0

**Status:** em andamento
**Tipo:** documento consolidado de auditoria read-only
**Data:** 17 de dezembro de 2026

Esta pasta registrará os resultados da auditoria técnica do projeto legado.
Nenhuma alteração foi aplicada ao Backend, Frontend, banco ou infraestrutura durante esta fase.

## Objetivo

Compreender o sistema atual antes de propor, aprovar ou implementar a transformação em TESTALUME.

## Evidências atuais

Backend:

- Diretório: `D:\Programing\ApiRest-BookCatalog`
- Projeto: `api_rest.csproj`
- Runtime: .NET 10
- Framework: ASP.NET Core Web API
- Persistência: SQLite com Entity Framework Core
- Identidade: JWT Bearer
- Documentação: Swagger/Swashbuckle

Frontend:

- Diretório: `D:\Programing\UI API - BookCatalog\Book-CatalogUI`
- Tecnologia: React 17 com JavaScript
- Aplicação: Create React App
- Router: React Router 5
- HTTP: Axios
- Interface: Bootstrap 4

## Escopo da auditoria

- inventário Backend;
- inventário Frontend;
- inventário de banco;
- inventário de infraestrutura;
- domínio antigo;
- riscos arquiteturais;
- arquitetura AS-IS;
- lacunas para validação;
- estratégia futura de migração.
