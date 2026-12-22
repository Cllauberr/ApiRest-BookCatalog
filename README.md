# TESTALUME

**Quality Engineering Knowledge Hub**

Monorepo inicial com aplicações independentes.

## Estrutura

- `frontend/`: projeto React atual, etapa inicial antes da migração Next.js.
- `backend/`: API ASP.NET Core .NET 10; PostgreSQL é o único provider de runtime.
- `contracts/`: contratos OpenAPI e geração de clientes.
- `docs/`: documentação de produto, arquitetura e auditoria.
- `.github/workflows/`: workflow inicial de CI do Backend.
- `pipelines/`: configurações futuras de deploy e outros pipelines.

## Estado

- A arquitetura-alvo foi aprovada.
- PostgreSQL está aprovado como banco-alvo.
- Next.js/TypeScript/Tailwind estão aprovados como stack-alvo.
- .NET 10 foi escolhido para o MVP; reavaliar .NET 11 antes do staging.
- O Backend usa PostgreSQL como único provider e lê a connection string de `TESTALUME_DATABASE_CONNECTIONSTRING` ou `ConnectionStrings:DefaultConnection`.
- A configuração local deve ser armazenada em User Secrets, nunca em `appsettings*.json`.
- Para CI e hosting, usar o secret store do provedor com injeção por ambiente; não manter segredos versionados nem fallback inseguro. Rotacionar antes do staging qualquer chave que já tenha sido compartilhada ou versionada.
- A chave JWT não fica em arquivos versionados. Em desenvolvimento, defina-a com `dotnet user-secrets set SecurityKey <valor de 32 bytes ou mais> --project backend\api_rest.csproj`.
- O desenvolvimento permanece local durante o detalhamento; o staging será definido antes da validação compartilhada.
- O arquivo SQLite legado foi preservado; não haverá importação automática. Conteúdo eventualmente útil deverá ser reclassificado e reintroduzido após aprovação do domínio; contas e hashes legados não serão migrados por esta estratégia.
- A migration PostgreSQL inicial não insere dados legados nem contas de demonstração.
- Migrations PostgreSQL serão aplicadas explicitamente, não durante o startup da API.
- Nenhum servidor PostgreSQL externo/staging foi selecionado; segredos de ambientes compartilhados só serão configurados quando o provedor for definido.

## Fluxos independentes

- Frontend: build, testes e deploy próprios.
- Backend: build, testes e deploy próprios.
- Contratos: validação independente.
- Documentação: revisão independente.
