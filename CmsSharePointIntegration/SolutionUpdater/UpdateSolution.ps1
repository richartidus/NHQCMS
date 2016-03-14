# Script updates the NATO CMS SharePoint solution to the latest version.
# The script will attempt to install the 'NATO CMS SharePoint Integration.wsp' located in the same folder as this script.

param([bool]$Confirm = $true, [string]$PackageUri = $null)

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

function UpgradeSiteFeature($FeatureDisplayName, $Site)
{
    Write-Host "Upgrading feature '$FeatureDisplayName' on '$Site'..."
    $siteFeatureDefinition = Get-SPFeature -Site $Site -Limit ALL | Where-Object { $_.Scope -eq "SITE" -and $_.DisplayName -eq $FeatureDisplayName }

    Write-Host "Current version: $($Site.Features[$siteFeatureDefinition.Id].Version)."
    $Site.Features[$siteFeatureDefinition.Id].Upgrade($false)
    Write-Host "Finished upgrading; now on version: $($Site.Features[$siteFeatureDefinition.Id].Version)."

    <#
    .SYNOPSIS
    Upgrades a site feature.

    .DESCRIPTION
    Upgrades a feature that has a scope of Site.

    .PARAMETER FeatureDisplayName
    Display name of the feature to upgrade.

	.PARAMETER Site
	The SharePoint Site containing the feature.
    #>
}

function UpgradeWebFeature($FeatureDisplayName, $RootWeb)
{
	$feature = Get-SPFeature | Where-Object { $_.DisplayName -eq $FeatureDisplayName }
	$allWebsUnderRoot = Get-SPWeb -Site $RootWeb -Limit All

	foreach($web in $allWebsUnderRoot)
	{
		if(($web.Features | Select -ExpandProperty "DefinitionId") -contains $feature.Id)
		{
			Write-Host "Toggling feature $($feature.DisplayName) on web $($web.Url)..." -NoNewline
			Disable-SPFeature $feature.Id -Url $web.Url -Confirm:$false
			Enable-SPFeature $feature.Id -Url $web.Url -Confirm:$false
            $web.Features[$feature.Id].Upgrade($false)
			Write-Host " Done."
		}
		else
		{
			Write-Host "Web $($web.Url) does not contain feature $($feature.DisplayName). Skipping."
		}
	}

	<#
    .SYNOPSIS
    Upgrades a web feature.

    .DESCRIPTION
    Disables and re-enables a feature that has a scope of Web, and also upgrades it.

    .PARAMETER FeatureDisplayName
    Display name of the feature to upgrade.

	.PARAMETER RootWeb
	URL to the root web to look for the feature within.
	Webs within the root web will also be searched.
    #>
}

function GetRootWebContainingTemplate($TemplateName)
{
    $allFarmSites = Get-SPSite

    $rootWeb = $null
    foreach($farmSite in $allFarmSites)
    {
        if(($farmSite.AllWebs | Select -ExpandProperty "WebTemplate") -contains $TemplateName)
        {
            $rootWeb = $farmSite.RootWeb
        }
    }

    if($rootWeb -ne $null)
    {
        Write-Host "Found root web $($rootWeb.Url)."
    }
    else
    {
        Write-Host "Could not find a web containing the template '$TemplateName'."
    }

    return $rootWeb

	<#
    .SYNOPSIS
    Get root web by template.

    .DESCRIPTION
    Finds a root web by searching all sub webs for a matching template.

    .PARAMETER TemplateName
    Base name of the template to search for.
    #>
}

function WriteTitle($Title)
{
    Write-Host
    Write-Host ("=" * ($Title.Length + 2))
    Write-Host " $Title "
    Write-Host ("=" * ($Title.Length + 2))

    <#
    .SYNOPSIS
    Writes a title.

    .DESCRIPTION
    Writes a string to the console formatted to look like a title or heading.

    .PARAMETER Title
    String to use as a title.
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

WriteTitle "Stage 1 - Retrieving Package"
if($PackageUri -eq "" -and $PackageUri -eq [String]::Empty)
{
    Write-Host "Skipping package download, using local package."
}
else
{
    DownloadFile $PackageUri $solutionName
}

WriteTitle "Stage 2 - Removing any Existing Packages"
$installedSolution = Get-SPSolution -Identity:$solutionName -ErrorAction:SilentlyContinue
if($installedSolution -ne $null)
{
    FullUninstallSolution $installedSolution
}

WriteTitle "Stage 3 - Installing Package"
$currentFolder = Get-Location
InstallSolution "$currentFolder\$solutionName"

WriteTitle "Stage 4 - Checking for Existing Installation"
$rootWeb = GetRootWebContainingTemplate "NCMS"
if($rootWeb -eq $null)
{
    Write-Host "Existing installation not found. Skipping upgrading and exiting."
    Exit
}

WriteTitle "Stage 5 - Upgrading Existing Features"
UpgradeSiteFeature -FeatureDisplayName "Nato.Cms.SharePointIntegration_CmsIntegrationSiteFeature" -Site $rootWeb.Site
UpgradeSiteFeature -FeatureDisplayName "Nato.Cms.SharePointIntegration_CmsIntegrationDgwmFeature" -Site $rootWeb.Site
UpgradeWebFeature -FeatureDisplayName "Nato.Cms.SharePointIntegration_CmsIntegrationWebFeature" -RootWeb $rootWeb.Url
Write-Host "Finished."