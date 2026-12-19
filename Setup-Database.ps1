# run from the extracted folder using powershell - alternative to the visual studio commands
# stop when powershell reports an error
$ErrorActionPreference = "Stop"
# switch to the project folder temporarily
Push-Location $PSScriptRoot
try {
    # restore nuget dependencies
    dotnet restore
    if ($LASTEXITCODE -ne 0) { throw "NuGet restore failed." }
    # restore the local ef command-line tool
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw "EF tool restore failed." }
    # create the initial migration only if there is no migrations folder
    if (-not (Test-Path "Migrations")) {
        dotnet ef migrations add InitialCreate
        if ($LASTEXITCODE -ne 0) { throw "Migration creation failed." }
    }
    # apply migrations to the configured sql server database
    dotnet ef database update
    if ($LASTEXITCODE -ne 0) { throw "Database update failed. Check appsettings.json and SQL Server." }
    Write-Host "Database ready. Run dotnet run or Ctrl+F5 in Visual Studio."
}
finally {
    # return to the previous folder
    Pop-Location
}
