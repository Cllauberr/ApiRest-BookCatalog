# Define TESTALUME_TEST_DATABASE_CONNECTIONSTRING a partir dos User Secrets, sem gravar nem exibir o valor.
if (-not $env:TESTALUME_TEST_DATABASE_CONNECTIONSTRING) {
    $project = Join-Path (Split-Path -Parent $PSScriptRoot) 'api_rest.csproj'
    $line = dotnet user-secrets list --project $project |
        Where-Object { $_ -like 'ConnectionStrings:DefaultConnection = *' }
    if (-not $line) { throw 'Configure ConnectionStrings:DefaultConnection nos User Secrets.' }

    $builder = New-Object System.Data.Common.DbConnectionStringBuilder
    $builder.set_ConnectionString($line.Substring($line.IndexOf('= ') + 2))
    $builder['Database'] = 'testalume_integration_tests'
    $env:TESTALUME_TEST_DATABASE_CONNECTIONSTRING = $builder.get_ConnectionString()
}
