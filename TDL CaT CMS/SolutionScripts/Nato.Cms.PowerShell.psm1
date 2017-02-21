$ErrorActionPreference = "Stop"

# Import SqlServer if not already loaded.
if (!(Get-Module SqlServer)) {
    Import-Module SqlServer -ErrorAction Stop
}

<#
.SYNOPSIS
Restores a backup of the CMS database using the settings defined in Private.ScriptConfiguration.xml.
#>
function Restore-Database
{
    $scriptDirectory = Get-ScriptDirectory
    [xml]$configFile = Get-Content "$scriptDirectory\Private.ScriptConfiguration.xml"

    $instance = $configFile.Database.Restore.Instance
    $targetDatabaseName = $configFile.Database.Restore.TargetDatabaseName
    $targetDatabaseDataFile = $configFile.Database.Restore.TargetDatabaseDataFile
    $targetDatabaseLogFile = $configFile.Database.Restore.TargetDatabaseLogFile

    $backupPath = $configFile.Database.Restore.BackupPath
    $sourceDatabaseName = $configFile.Database.Restore.SourceDatabaseDataName
    $sourceDatabaseLogName = $configFile.Database.Restore.SourceDatabaseLogName

    Close-DatabaseConnections -Instance $instance -Database $targetDatabaseName

    $relocateData = New-Object Microsoft.SqlServer.Management.Smo.RelocateFile($sourceDatabaseName, $targetDatabaseDataFile)
    $relocateLog = New-Object Microsoft.SqlServer.Management.Smo.RelocateFile($sourceDatabaseLogName, $targetDatabaseLogFile)

    Write-Host "Database will be restored using the following parameters:`n" `
        "-ServerInstance: $instance`n" `
        "-Database: $targetDatabaseName`n" `
        "-BackupFile: $backupPath`n" `
        "-RelocateFile (Data): $sourceDatabaseName > $targetDatabaseDataFile`n"`
        "-RelocateFile (Log): $sourceDatabaseLogName > $targetDatabaseLogFile`n"`
        "-ReplaceDatabase"

    Write-Host "Restoring database... " -NoNewline
    Restore-SqlDatabase `
        -ServerInstance $instance `
        -Database $targetDatabaseName `
        -BackupFile $backupPath `
        -RelocateFile @($relocateData, $relocateLog) `
        -ReplaceDatabase
    Write-Host "Done"

    Add-DevelopmentUsers
}

<#
.SYNOPSIS
Adds development users to the database defined in Private.ScriptConfiguration.xml.
#>
function Add-DevelopmentUsers
{
    $scriptDirectory = Get-ScriptDirectory

    $sqlFolder = "$scriptDirectory\..\..\SQL";

    [xml]$configFile = Get-Content "$scriptDirectory\Private.ScriptConfiguration.xml"
    $instance = $configFile.Database.Restore.Instance
    $targetDatabaseName = $configFile.Database.Restore.TargetDatabaseName

    Write-Host "Adding development users... " -NoNewline
    (Get-Content "$sqlFolder\Development Users.sql").Replace('[cms]', "[$targetDatabaseName]") | Set-Content "$sqlFolder\Development Users.sql.tmp"
    Invoke-Sqlcmd -Server $instance -Database $targetDatabaseName -Verbose -InputFile "$sqlFolder\Development Users.sql.tmp"
    Write-Host "Done"
}

<#
.SYNOPSIS
Closes existing connections to a SQL database.
#>
function Close-DatabaseConnections
{
    param(
        [Parameter(Position = 0, Mandatory = $true)]
        [string] $Instance,
        [Parameter(Position = 1, Mandatory = $true)]
        [string] $Database
    )

    $sqlServer = New-Object Microsoft.SqlServer.Management.Smo.Server($Instance)

    Write-Host "Closing all connections to database '$Database' on instance '$Instance'... " -NoNewline
    $sqlServer.KillAllProcesses($Database)
    Write-Host "Done"
}

<#
.SYNOPSIS
Rebuilds the CMS database from scratch.
#>
function Rebuild-Database
{
    $scriptDirectory = Get-ScriptDirectory
    [xml]$configFile = Get-Content "$scriptDirectory\Private.ScriptConfiguration.xml"

    $targetServerName = $configFile.Database.Restore.Instance
    $targetDbName = $configFile.Database.Restore.TargetDatabaseName

    $scriptDirectory = Get-ScriptDirectory
    $scriptsLocation = "$scriptDirectory\..\..\SQL";

    $sqlServer = New-Object Microsoft.SqlServer.Management.Smo.Server($targetServerName)

    $sqlServer.KillAllProcesses($targetDbName)
    $sqlServer.Databases[$targetDbName].Drop()

    Update-Database -ProjectName "Nato.Cms.Domain.Repositories"

    (Get-Content "$scriptsLocation\1 InstallationAndMigrationScript.sql").Replace('[cms]', $targetDbName) | Set-Content "$scriptsLocation\1 InstallationAndMigrationScript.sql.tmp"
    (Get-Content "$scriptsLocation\2 NTDLIPMigrationScript.sql").Replace('[cms]', $targetDbName) | Set-Content "$scriptsLocation\2 NTDLIPMigrationScript.sql.tmp"
    (Get-Content "$scriptsLocation\3 DGWMUpdateScript.sql").Replace('[cms]', $targetDbName) | Set-Content "$scriptsLocation\3 DGWMUpdateScript.sql.tmp"
    (Get-Content "$scriptsLocation\Development Users.sql").Replace('[cms]', $targetDbName) | Set-Content "$scriptsLocation\Development Users.sql.tmp"
    Invoke-Sqlcmd -Server $targetServerName -Database $targetDbName -Verbose -inputFile "$scriptsLocation\1 InstallationAndMigrationScript.sql.tmp"
    Invoke-Sqlcmd -Server $targetServerName -Database $targetDbName -Verbose -inputFile "$scriptsLocation\2 NTDLIPMigrationScript.sql.tmp"
    Invoke-Sqlcmd -Server $targetServerName -Database $targetDbName -Verbose -inputFile "$scriptsLocation\3 DGWMUpdateScript.sql.tmp"
    Invoke-Sqlcmd -Server $targetServerName -Database $targetDbName -Verbose -inputFile "$scriptsLocation\Development Users.sql.tmp"

    Write-Host 'Done'
}

<#
.SYNOPSIS
Re-scaffolds the latest migration.
#>
function Rescaffold-Migration
{
    $allMigrations = Get-ChildItem "Nato.Cms.Domain.Repositories\Migrations\*.cs" -Exclude *.Designer.cs,Configuration.cs | Sort-Object Name -descending
    $latestMigrationName = $allMigrations[0].BaseName
    $secondLatestMigrationName = $allMigrations[1].BaseName

    Update-Database -ProjectName "Nato.Cms.Domain.Repositories" -TargetMigration $secondLatestMigrationName
    Add-Migration $latestMigrationName -ProjectName "Nato.Cms.Domain.Repositories"
    Update-Database -ProjectName "Nato.Cms.Domain.Repositories"
}

<#
.SYNOPSIS
Gets the path this script is located in (not the working directory).
Taken from http://stackoverflow.com/a/15402264
#>
function Get-ScriptDirectory {
    Split-Path -Parent $PSCommandPath
}

Export-ModuleMember @( 'Rebuild-Database', 'Rescaffold-Migration', 'Restore-Database' )
