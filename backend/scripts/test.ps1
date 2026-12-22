# Executa os testes usando o PostgreSQL local, sem gravar nem exibir a connection string.
$ErrorActionPreference = 'Stop'
$backend = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'use-test-database.ps1')

foreach ($project in 'UnitTests', 'IntegrationTests') {
    dotnet test (Join-Path $backend "tests\Testalume.$project") --nologo @args
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
