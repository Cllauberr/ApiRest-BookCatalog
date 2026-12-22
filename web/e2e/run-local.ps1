# Executa o teste ponta a ponta no banco de testes local.
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\..\backend\scripts\use-test-database.ps1')
Set-Location (Split-Path -Parent $PSScriptRoot)
npm.cmd run e2e -- @args
exit $LASTEXITCODE
