param([string]$PackageUri = $null)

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

function RegisterTask($TaskName)
{
    $guid = [Guid]::NewGuid()
	$action = New-ScheduledTaskAction -Execute PowerShell.exe -Argument "powershell -c '.\UpdateSolution.ps1 -Confirm:0 -TaskGuid:$TaskName' -Verbose >> .\$TaskName.log 2>&1" -WorkingDirectory (Get-Location).Path
	$taskDefinition = New-ScheduledTask -Action $action
	$task = Register-ScheduledTask -TaskName $TaskName -InputObject $taskDefinition
	return $task
}

function WaitForTask($TaskName)
{
	do {
		$task = Get-ScheduledTask -TaskName $TaskName
		Write-Host "." -NoNewline
		Start-Sleep -Seconds:1
	}
	while($task.State -eq "Running")
}

###################
# START OF SCRIPT #
###################

$instanceGuid = [Guid]::NewGuid()
Write-Host "Using $instanceGuid for tasks and log files."

$solutionName = 'NATO CMS SharePoint Integration.wsp'
$updateScriptName = 'UpdateSolution.ps1'

if($PackageUri -eq "" -and $PackageUri -eq [String]::Empty)
{
    Write-Host "Skipping package download, using local package."
}
else
{
    DownloadFile ($PackageUri + $solutionName) $solutionName
	DownloadFile ($PackageUri + $updateScriptName) $updateScriptName
}

$taskDefinition = RegisterTask $instanceGuid
Start-ScheduledTask -InputObject $taskDefinition
WaitForTask $instanceGuid
Unregister-ScheduledTask -TaskName $instanceGuid -Confirm:$false

Get-Content ".\$instanceGuid.log"
if((Test-Path ".\$instanceGuid.success") -eq $false)
{
    Write-Host "Cannot find success file, marking build as failure."
    exit 1
}

Remove-Item ".\$solutionName"
Remove-Item ".\$updateScriptName"
Remove-Item ".\$instanceGuid.log"
Remove-Item ".\$instanceGuid.success"
