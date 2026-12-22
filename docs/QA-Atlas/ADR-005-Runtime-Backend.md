# ADR-005: Runtime Backend

**Status:** manter .NET 10 LTS no MVP; revisão do .NET 11 concluída em 18/12/2026
**Data:** 17 de dezembro de 2026

## Decisao

Manter o Backend em .NET 10 durante o MVP. Reavaliar a adoção do .NET 11 antes
do staging, sem fazer a atualização como parte da implementação atual.

## Evidência do ambiente

- Projetos Backend e de testes usam `net10.0`.
- Ambiente local: SDK .NET 10.0.404; runtimes ASP.NET Core e .NET Core
  10.0.15; SDK e runtimes .NET 11 não estão instalados.
- A política oficial consultada lista .NET 10 LTS e .NET 11 STS como ativos,
  ambos com fim de suporte em 14/11/2028.
- A política lista .NET 10.0.16 como patch mais recente em 08/12/2026; o runtime
  local 10.0.15 precisa ser atualizado antes da validação compartilhada.
- O SDK .NET 11.0.101 está disponível para instalação, mas instalar o SDK não
  altera por si só o target do projeto e não é necessário para manter .NET 10.
- As linhas EF Core 11.0.1 e Npgsql EF Core 11.0.0 já estão publicadas; a
  adoção ainda exigiria SDK, atualização coordenada e validação de dependências.
- O Backend usa EF Core 10.0.16 e Npgsql EF Core 10.0.1; não foi identificada
  necessidade funcional ou operacional que justifique migrar para STS agora.

## Consequências

- Evita alterações de framework e dependências durante a fundação do MVP.
- Não há ganho de data de suporte ao migrar imediatamente, pois ambas as
  versões terminam em 14/11/2028.
- Manter .NET 10 LTS: .NET 11 não estende o fim de suporte observado e aumenta
  o escopo de migração do MVP sem benefício comprovado.
- Atualizar o runtime local e os runtimes de CI/hosting ao patch .NET 10
  suportado antes da validação compartilhada; manter o SDK compatível com
  `net10.0`.
- Reavaliar target apenas se dependência, hosting, desempenho ou suporte
  exigirem; não instalar SDK .NET 11 nem alterar target por este ADR.

Fontes consultadas em 18/12/2026:
[política oficial de suporte .NET](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
e [downloads do .NET 11](https://dotnet.microsoft.com/en-us/download/dotnet/11.0).
