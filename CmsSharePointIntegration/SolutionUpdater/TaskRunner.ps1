# Script begins an update of the SharePoint solution using a scheduled task.
# This script is used by CI so the package can be deployed on a remote machine.

param([string]$Username, [string]$Password, [string]$PackageUri = $null)

#############
# FUNCTIONS #
#############
function DownloadFile($FileUri, $OutputFilename)
{
	Write-Host "Downloading file from: $FileUri"
	Invoke-WebRequest -Uri:$FileUri -OutFile:$OutputFilename
	Write-Host "File saved as $OutputFilename"

	<#
    .SYNOPSIS
    Downloads a file.

    .DESCRIPTION
    Downloads a file from the provided URI to the directory the script is running from.

    .PARAMETER FileUri
    The URI of the file to download.

	.PARAMETER OutputFilename
	The filename to give the retrieved file.
    #>
}

function RegisterTask($TaskName, $Username, $Password)
{
    $guid = [Guid]::NewGuid()
	$action = New-ScheduledTaskAction `
		-Execute PowerShell.exe `
		-Argument "PowerShell.exe -WindowStyle Hidden -Command '.\UpdateSolution.ps1 -Confirm:0 -TaskGuid:$TaskName' >> .\$TaskName.log 2>&1" `
		-WorkingDirectory (Get-Location).Path
	$taskDefinition = New-ScheduledTask -Action $action
	$task = Register-ScheduledTask -TaskName $TaskName -InputObject $taskDefinition -User $Username -Password $Password
	return $task

	<#
    .SYNOPSIS
    Registers a task.

    .DESCRIPTION
    Creates a task in the task scheduler to update the SharePoint solution.

    .PARAMETER TaskName
    Name to use for the task.
    #>
}

function WaitForTask($TaskName)
{
	Write-Host "Waiting for task $TaskName to complete" -NoNewline
	do {
		$task = Get-ScheduledTask -TaskName $TaskName
		Write-Host "." -NoNewline
		Start-Sleep -Seconds:1
	}
	while($task.State -eq "Running")

	<#
    .SYNOPSIS
    Waits for a task to complete.

    .DESCRIPTION
    Waits for a task to stop being in the Running state.
	Writes dots to the console while waiting.

    .PARAMETER TaskName
    Name of the task to check the status of.
    #>
}

function Cleanup($SolutionName, $UpdateScriptName, $LogBaseName)
{
	Remove-Item ".\$SolutionName"
	Remove-Item ".\$UpdateScriptName"
	Remove-Item ".\$LogBaseName.log"
	Remove-Item ".\$LogBaseName.success"

	<#
    .SYNOPSIS
    Cleans up created files.

    .DESCRIPTION
    Removes any files created by the task script.
	Logs are also removed as they are written to the console for CI to store.

    .PARAMETER SolutionName
    Name of the SharePoint solution file to delete.

	.PARAMETER UpdateScriptName
	Name of the updater script file to delete.

	.PARAMETER LogBaseName
	Base name (without extension) of the log file names to delete.
    #>
}

###################
# START OF SCRIPT #
###################
$scriptName = $MyInvocation.MyCommand.Name
$solutionName = 'NATO CMS SharePoint Integration.wsp'
$updateScriptName = 'UpdateSolution.ps1'

$instanceGuid = [Guid]::NewGuid()
Write-Host "Using $instanceGuid for tasks and log files."

if($PackageUri -eq "" -and $PackageUri -eq [String]::Empty)
{
    Write-Host "Skipping package download, using local package."
}
else
{
    DownloadFile -FileUri ($PackageUri + $solutionName) -OutputFilename $solutionName
	DownloadFile -FileUri ($PackageUri + $updateScriptName) -OutputFilename $updateScriptName
}

$taskDefinition = RegisterTask -TaskName $instanceGuid -Username $Username -Password $Password
Start-ScheduledTask -InputObject $taskDefinition
WaitForTask -TaskName $instanceGuid
Unregister-ScheduledTask -TaskName $instanceGuid -Confirm $false

Get-Content -Path ".\$instanceGuid.log"
if((Test-Path -Path ".\$instanceGuid.success") -eq $false)
{
    throw "Cannot find success file, marking build as failure."
}

Cleanup -SolutionName $solutionName -UpdateScriptName $updateScriptName -LogBaseName $instanceGuid
Write-Host "Finished $scriptName."
