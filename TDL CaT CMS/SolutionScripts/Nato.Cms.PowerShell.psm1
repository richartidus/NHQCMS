function Restore-Database
{
	$scriptDirectory = Get-ScriptDirectory
	[xml]$configFile = Get-Content "$scriptDirectory\DatabaseConfiguration.xml"

	$instance = $configFile.Database.Restore.Instance
	$targetDatabaseName = $configFile.Database.Restore.TargetDatabaseName
	$targetDatabaseDataFile = $configFile.Database.Restore.TargetDatabaseDataFile
	$targetDatabaseLogFile = $configFile.Database.Restore.TargetDatabaseLogFile

	$backupPath = $configFile.Database.Restore.BackupPath
	$sourceDatabaseName = $configFile.Database.Restore.SourceDatabaseDataName
	$sourceDatabaseLogName = $configFile.Database.Restore.SourceDatabaseLogName

	Close-DatabaseConnections -Instance "DEV-MSSQL16" -Database "NAT001_BN_DEV"

	$RelocateData = New-Object Microsoft.SqlServer.Management.Smo.RelocateFile("CMS", "c:\Database Backups\inDB.mdf")
	$RelocateLog = New-Object Microsoft.SqlServer.Management.Smo.RelocateFile("CMS_Log", "c:\Database Backups\inDB.ldf")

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
		-RelocateFile @($RelocateData, $RelocateLog) `
		-ReplaceDatabase
	Write-Host "Done"
}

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

function Get-ScriptDirectory {
	# Taken from http://stackoverflow.com/a/15402264

    Split-Path -Parent $PSCommandPath
}

Export-ModuleMember @( 'Rebuild-Database', 'Rescaffold-Migration', 'Restore-Database' )
