# Script updates the NATO CMS SharePoint solution to the latest version.
# The script will attempt to install the 'NATO CMS SharePoint Integration.wsp' located in the same folder as this script.

param([string]$PackageUri, [string]$SiteUrl, [bool]$Confirm = $true)

#############
# FUNCTIONS #
#############
function EnsureSnapinLoaded($SnapinName)
{
    if ((Get-PSSnapin -Name:$SnapinName -ErrorAction:SilentlyContinue) -eq $null)
    {
        Add-PSSnapin -Name:$SnapinName
    }

    <#
    .SYNOPSIS
    Ensures that a Snapin is loaded.

    .DESCRIPTION
    Ensures that a PowerShell Snapin has been loaded.
    If the Snapin is not loaded, the function will load it.

    .PARAMETER SnapinName
    The full name of the Snapin to load (e.g. Microsoft.SharePoint.PowerShell).
    #>
}

function GetApproval($Prompt)
{
    $title = "Approval Required"

    $abortOption = New-Object System.Management.Automation.Host.ChoiceDescription '&Abort', 'Abort the action.'
    $continueOption = New-Object System.Management.Automation.Host.ChoiceDescription '&Continue', 'Continue the action.'
    $options = [System.Management.Automation.Host.ChoiceDescription[]] ($abortOption, $continueOption)

    $selectedChoice = $host.ui.PromptForChoice($title, $Prompt, $options, 0)

    if($selectedChoice -eq 1)
    {
        # Continue was chosen.
        return $true
    }
    else
    {
        # Continue was not chosen.
        return $false
    }

    <#
    .SYNOPSIS
    Gets user approval to continue an action.

    .DESCRIPTION
    Shows a prompt to the user to continue running an action or not.
    Function does not enforce stopping the script, it return the option the user selected.
    Prompt contains a Abort and a Continue option.
    Returns $true if the user selected Continue, otherwise returns $false.

    .PARAMETER Prompt
    The message to display to the user.
    #>
}

function FullUninstallSolution($Solution)
{
    Write-Host "Removing SharePoint solution '$($Solution.Name)'."

    if($Solution.Deployed -eq $true)
    {
        Write-Host "Solution is deployed. Uninstalling..."
        Uninstall-SPSolution -Identity:$Solution.Name -Confirm:$false
    }

    Write-Host "Removing solution..."
    WaitForNoJobsOnSolution $Solution
    Remove-SPSolution -Identity:$Solution.Name -Confirm:$false

    Write-Host "Finished removing solution."

    <#
    .SYNOPSIS
    Fully removes a SharePoint solution.

    .DESCRIPTION
    Removes a SharePoint solution.
    If the solution is deployed (installed) it is first retracted (uninstalled).

    .PARAMETER Solution
    The SharePoint solution to remove (loaded via the Get-SPSolution cmdlet).
    #>
}

function WaitForNoJobsOnSolution($Solution)
{
    Write-Host "Waiting for '$($Solution.Name)' to have no jobs..." -NoNewline

    while($Solution.JobExists){
        Write-Host "." -NoNewline
        Start-Sleep -Seconds:1
    }

    Write-Host " Done."

    <#
    .SYNOPSIS
    Waits for a solution to have no jobs.

    .DESCRIPTION
    Waits for a SharePoint solution to have no remaining jobs against it.
    Writes a waiting message to the host while there are still jobs running.
    This method will block until there are no remaining jobs.

    .PARAMETER Solution
    The SharePoint solution to wait for no jobs on (loaded via the Get-SPSolution cmdlet).
    #>
}

function EnsureFileExists($FilePath)
{
    $fileExists = Test-Path $FilePath

    if($fileExists -eq $false)
    {
        Write-Host "File was not found. A file was excepted at the path '$FilePath'."
    }

    return $fileExists

    <#
    .SYNOPSIS
    Ensures that a file exists.

    .DESCRIPTION
    Ensures that a file exists at a specified path.
    Writes a message to the host if the file does not exist.
    Returns $true if a file exists at the path, $false otherwise.

    .PARAMETER FilePath
    The full path to the file to test for.
    #>
}

function InstallSolution($PackagePath)
{
    $packageExists = EnsureFileExists $PackagePath

    if($packageExists)
    {
        $installedSolution = Add-SPSolution -LiteralPath:$PackagePath -Confirm:$false
        Write-Host "Finished installing solution."

        Install-SPSolution -Identity:$installedSolution.Name -GACDeployment -Confirm:$false
		WaitForNoJobsOnSolution($installedSolution)
        Write-Host "Finished deploying solution."
    }

    <#
    .SYNOPSIS
    Installs a SharePoint solution.

    .DESCRIPTION
    Adds a SharePoint solution.
    The solution is then deployed (installed) into the global assembly cache of the SharePoint farm.

    .PARAMETER PackagePath
    The full path to the SharePoint package to install.
    #>
}

function EnableFeature($siteUrl, $featureName)
{
	$enabledFeature = Get-SPFeature -Site:$siteUrl -Identity:$featureName -ErrorAction:SilentlyContinue
	if($enabledFeature -eq $null)
	{
		Write-Host "Feature $featureName not enabled, enabling."
		Enable-SPFeature -Url:$siteUrl -Identity:$featureName
	}
	else
	{
		Write-Host "Feature $featureName is already enabled, check whether we need to upgrade to $($enabledFeature.Version)."
		$site = Get-SPSite $siteUrl
		$featureToUpgrade = $site.QueryFeatures([Guid]$enabledFeature.Id.Guid, $true)
		foreach($feature in $featureToUpgrade)
		{
			Write-Host "Feature $featureName is $($feature.Version), upgrading."
			$feature.Upgrade($false)
			$newVersion = $feature.Version
			Write-Host "Feature $featureName upgraded to $newVersion."
		}
		Write-Host "Feature $featureName upgrade check complete."
	}

    <#
    .SYNOPSIS
    Enables/upgrades a SharePoint feature.

    .DESCRIPTION
    Enables a SharePoint feature.
    If the feature is enabled already, upgrades it.

    .PARAMETER siteUrl
    The URL to the site collection the feature is to be enabled on.

	.PARAMETER featureName
    The identity of the feature to enable/upgrade.
    #>
}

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

###################
# START OF SCRIPT #
###################
EnsureSnapinLoaded "Microsoft.SharePoint.PowerShell"

$solutionName = 'NATO CMS SharePoint Integration.wsp'

if($Confirm -eq $true)
{
	$approvalPrompt = "Continuing will retract and remove any installed NATO CMS SharePoint solutions. The latest version will then be installed."
	$approvalResult = GetApproval $approvalPrompt
	if($approvalResult -ne $true)
	{
		Exit
	}
}

DownloadFile $PackageUri $solutionName

$installedSolution = Get-SPSolution -Identity:$solutionName -ErrorAction:SilentlyContinue
if($installedSolution -ne $null)
{
    FullUninstallSolution $installedSolution
}

$currentFolder = Get-Location
InstallSolution "$currentFolder\$solutionName"

#EnableFeature $SiteUrl "Nato.Cms.SharePointIntegration_CmsIntegrationSiteFeature"
#EnableFeature $SiteUrl "Nato.Cms.SharePointIntegration_CmsIntegrationDgwmFeature"

psconfig -cmd upgrade -inplace b2b
