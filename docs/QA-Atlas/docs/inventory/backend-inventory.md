# Backend | Inventário AS-IS

## Classificacao

- Tecnologias, arquivos e comportamentos desta pagina são fatos observados no projeto atual.
- Nenhuma recomendação de redesign é tratada como fato.

## Projeto

- Projeto único: `api_rest.csproj`.
- Solução: `api_rest.sln`.
- SDK: Microsoft.NET.Sdk.Web.
- Target framework observado: `net10.0`.
- ASP.NET Core: Web API com controllers.
- Nullable reference types habilitado.
- Implicit usings habilitado.

## Pacotes relevantes

- `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16.
- `Microsoft.EntityFrameworkCore` 10.0.16.
- `Microsoft.EntityFrameworkCore.Sqlite` 10.0.16.
- `Microsoft.EntityFrameworkCore.Design` 10.0.16.
- `Swashbuckle.AspNetCore` 9.0.4.
- `System.IdentityModel.Tokens.Jwt` 8.25.0.
- `Microsoft.Bcl.Cryptography` 10.0.16.

## Estrutura observada

```text
Controllers/
Domain/
  Models/
  Repositories/
  Services/
  Helpers/
Persistence/
  Context/
  Repositories/
Resources/
Services/
Communication/
Mapping/
Migrations/
Util/
Properties/
```

## Controllers

### AuthenticationController

- Rota: `api/Authentication`.
- Endpoint confirmado: `POST api/Authentication/login`.
- Permissão: `AllowAnonymous`.
- Recebe login e senha.
- Retorna 200 com token e dados básicos do usuário.
- Retorna 400 por validação e 401 por credenciais inválidas.

### CategoryController

- Rota: `api/Category`.
- Exige autorização.
- GET da coleção.
- POST de criação.
- GET por ID.
- GET por nome em `search/{name}`.
- PUT por ID.
- DELETE por ID.

### ProductController

- Rota: `api/Product`.
- Exige autorização.
- GET da coleção.
- GET por ID.
- GET por gênero em `by-type/{bookType}`.

## Camadas

- Controllers mapeiam DTOs e chamam interfaces de serviço.
- Serviços dependem de interfaces de repositório e Unit of Work.
- Repositórios usam `AppDbContext`.
- Alguns métodos usam `AsNoTracking()`.
- Métodos assíncronos recebem `CancellationToken`.
- DTOs de API usam records sealed.

## Entidades

- `Category`
- `Product`
- `Author`
- `User`

## Persistencia

- SQLite local.
- Connection string: `Data Source=api-rest.db`.
- EF Core aplica migrations na inicialização.
- Migration inicial cria quatro tabelas de domínio e índices.
- Migration adicional atualiza os hashes seed de usuários.

## Segurança observada

- JWT Bearer validando issuer, audience, lifetime e signing key.
- `ClockSkew` configurado como zero.
- PBKDF2 com salt para senhas.
- Chave JWT presente em `appsettings.json`.
- Sem prova de integração com User Secrets ou variável de ambiente no projeto atual.
- Sem política CORS explícita.

## API e documentação

- Swagger/Swashbuckle configurado.
- JSON serializa enums como string.
- XML comments incluídos no Swagger.
- Swagger UI na raiz em configuração atual.
- Problem Details usado em alguns fluxos.
- A validação geral ainda não é uniforme em todas as respostas.

## Testes observados

- Nenhum projeto de teste identificado.
- Nenhuma classe `.Tests`.
- Nenhum relatório de cobertura identificado.
- Nenhum pipeline identificado.
