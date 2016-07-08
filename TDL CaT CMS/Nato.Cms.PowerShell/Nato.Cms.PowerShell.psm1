function Rebuild-Database
{
    push-location
    Import-Module "SQLPS"
    pop-location

    $targetServerName = 'localhost'
    $targetDbName = 'CMS'
    $scriptsLocation = 'C:\Users\chris\Desktop\workspace\NAT001-CMS\SQL';

    $sqlServer = New-Object Microsoft.SqlServer.Management.Smo.Server($targetServerName)

    $sqlServer.KillAllProcesses($targetDbName)
    $sqlServer.Databases[$targetDbName].Drop()

    Update-Database -ProjectName "Nato.Cms.Domain.Repositories"

    (Get-Content '..\SQL\1 InstallationAndMigrationScript.sql').Replace('[cms]', $targetDbName) | Set-Content '..\SQL\1 InstallationAndMigrationScript.sql.tmp'
    (Get-Content '..\SQL\2 NTDLIPMigrationScript.sql').Replace('[cms]', $targetDbName) | Set-Content '..\SQL\2 NTDLIPMigrationScript.sql.tmp'
    (Get-Content '..\SQL\3 DGWMUpdateScript.sql').Replace('[cms]', $targetDbName) | Set-Content '..\SQL\3 DGWMUpdateScript.sql.tmp'
    (Get-Content '..\SQL\Development Users.sql').Replace('[cms]', $targetDbName) | Set-Content '..\SQL\Development Users.sql.tmp'
    Invoke-Sqlcmd -Server $targetServerName -Database $targetDbName -Verbose -inputFile '..\SQL\1 InstallationAndMigrationScript.sql.tmp'
    Invoke-Sqlcmd -Server $targetServerName -Database $targetDbName -Verbose -inputFile '..\SQL\2 NTDLIPMigrationScript.sql.tmp'
    Invoke-Sqlcmd -Server $targetServerName -Database $targetDbName -Verbose -inputFile '..\SQL\3 DGWMUpdateScript.sql.tmp'
    Invoke-Sqlcmd -Server $targetServerName -Database $targetDbName -Verbose -inputFile '..\SQL\Development Users.sql.tmp'

    Write-Host 'Done'
}

function Rescaffold-Migration
{
    $allMigrations = Get-ChildItem "Nato.Cms.Domain.Repositories\Migrations\*.cs" -Exclude *.Designer.cs,Configuration.cs | Sort-Object Name -descending
    $latestMigrationName = $allMigrations[0].BaseName
    $secondLatestMigrationName = $allMigrations[1].BaseName

    Update-Database -ProjectName "Nato.Cms.Domain.Repositories" -TargetMigration $secondLatestMigrationName
    Add-Migration $latestMigrationName -ProjectName "Nato.Cms.Domain.Repositories"
    Update-Database -ProjectName "Nato.Cms.Domain.Repositories"
}

Export-ModuleMember @( 'Rebuild-Database', 'Rescaffold-Migration' )
