# TESTALUME Backend

ASP.NET Core Web API em .NET 10, monólito modular sobre PostgreSQL.

## Organização

| Pasta | Responsabilidade |
|---|---|
| `Modules/Identity` | Contas, sessão com refresh rotativo, TOTP (ASP.NET Core Identity) |
| `Modules/Authorization` | Papéis e permissões por módulo, concessões auditadas |
| `Modules/Library` | Categorias, recursos, versões, revisão, apelações e disponibilidade |
| `Infrastructure` | EF Core, `ProblemDetails`, paginação |

Contrato: [`../contracts/testalume-api-v1.draft.yaml`](../contracts/testalume-api-v1.draft.yaml).
Um teste falha se as rotas implementadas divergirem dele.

## Configuração local

A API só executa em `Development`, porque ainda não há provedor de e-mail.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>"
dotnet user-secrets set SecurityKey "<valor aleatório com 32 bytes ou mais>"
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update
dotnet run
```

O Swagger fica em `http://localhost:5000/swagger`. Os e-mails simulados são
gravados em `.local/emails/` (ignorada pelo Git, pois contém tokens).

## Administração

Crie e confirme a conta pela aplicação e depois conceda o papel:

```powershell
dotnet run -- admin grant-role <email> <Contributor|Reviewer|EditorialAdmin> test-case-library "<motivo>"
dotnet run -- admin grant-role <email> PlatformAdmin global "<motivo>"
dotnet run -- admin grant-permission <email> <review.approve|review.reject|review.request-changes|appeal.decide> test-case-library "<motivo>"
dotnet run -- admin revoke-role <email> <papel> <módulo|global> "<motivo>"
dotnet run -- admin reset-mfa <email> "<motivo>"
```

`EditorialAdmin` e `PlatformAdmin` não exercem nenhuma permissão até ativar o
segundo fator. Autores não revisam as próprias versões.

## Testes

```powershell
.\scripts\test.ps1
```

Usa o PostgreSQL local e **apaga e recria** o banco
`testalume_integration_tests`; outros nomes são recusados.

## Limitações antes do staging

- provedor de e-mail e chaves de Data Protection persistidas;
- limite de requisições por IP, que atrás do BFF é compartilhado por todos;
- convite de coautor e concessão de papéis pela interface não existem;
- privacidade, retenção e hospedagem continuam pendentes.
