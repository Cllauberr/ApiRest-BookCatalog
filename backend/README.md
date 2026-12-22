# TESTALUME Backend

Cópia inicial do catálogo de livros existente.

## Estado atual

- .NET 10;
- ASP.NET Core Web API;
- PostgreSQL como único provider de runtime;
- Entity Framework Core;
- JWT Bearer;
- Swagger/Swashbuckle.

## Organização modular (transição)

- `Identity` está organizada em `Modules/Identity`, com API, aplicação, domínio e infraestrutura;
- `Catalog` está organizada em `Modules/Catalog`, com API, aplicação, domínio e infraestrutura;
- `AppDbContext` e `BaseRepository` ficam na infraestrutura compartilhada em `Infrastructure/Persistence`;
- helpers de API específicos ficam nos módulos; validação compartilhada de `ModelState` fica em `Infrastructure/Api`;
- os mapeamentos EF de `Catalog` e `Identity` ficam junto às respectivas infraestruturas;
- os namespaces persistentes do EF e os arquivos de migration permanecem estáveis nesta etapa.
- a extração do restante será gradual para preservar rotas, modelo de dados e comportamento.

## Persistência e migrations

- connection string local configurada via User Secrets em `ConnectionStrings:DefaultConnection` (fora do repositório);
- aplicar migrations explicitamente com `dotnet ef database update`;
- migration inicial aplicada ao banco local `testalume`; migrations futuras continuam explícitas;
- em `Development`, a API usa `SslMode=Prefer`; nos demais ambientes, exige SSL;
- não importar nem remover o banco SQLite legado sem plano de migração de dados aprovado.
- a migration inicial não inclui contas ou registros de demonstração do catálogo de livros;
- usuários precisarão ser provisionados por um fluxo de identidade antes de autenticar.

## Testes

Execute os testes unitários com:

```powershell
dotnet test .\tests\Testalume.UnitTests\Testalume.UnitTests.csproj
```

Os testes unitários verificam a composição dos módulos e os mapeamentos do EF Core sem abrir conexão com o banco. O workflow `../.github/workflows/backend-ci.yml` executa as suítes unitária e de integração em cada push e pull request.

Os testes de integração ficam em `tests/Testalume.IntegrationTests` e exigem uma instância PostgreSQL descartável. Configure `TESTALUME_TEST_DATABASE_CONNECTIONSTRING` apontando exclusivamente para o banco `testalume_integration_tests`; o teste rejeita outros nomes de banco. O CI provisiona um PostgreSQL temporário. Para executá-los localmente:

```powershell
dotnet test .\tests\Testalume.IntegrationTests\Testalume.IntegrationTests.csproj --configuration Release
```

## Próximo trabalho

- continuar a extração gradual dos componentes para os módulos;
- aprovar o modelo do domínio TESTALUME antes de substituir o catálogo legado;
- publicar o contrato OpenAPI aprovado em `contracts/`.

Não representa a aplicação final.
