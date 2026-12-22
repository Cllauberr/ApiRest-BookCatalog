# Executa os testes usando o PostgreSQL local, sem gravar nem exibir a connection string.
$ErrorActionPreference = 'Stop'
$backend = Split-Path -Parent $PSScriptRoot

if (-not $env:TESTALUME_TEST_DATABASE_CONNECTIONSTRING) {
    $line = dotnet user-secrets list --project (Join-Path $backend 'api_rest.csproj') |
        Where-Object { $_ -like 'ConnectionStrings:DefaultConnection = *' }
    if (-not $line) { throw 'Configure ConnectionStrings:DefaultConnection nos User Secrets.' }

    $builder = New-Object System.Data.Common.DbConnectionStringBuilder
    $builder.set_ConnectionString($line.Substring($line.IndexOf('= ') + 2))
    $builder['Database'] = 'testalume_integration_tests'
    $env:TESTALUME_TEST_DATABASE_CONNECTIONSTRING = $builder.get_ConnectionString()
}

foreach ($project in 'UnitTests', 'IntegrationTests') {
    dotnet test (Join-Path $backend "tests\Testalume.$project") --nologo @args
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
