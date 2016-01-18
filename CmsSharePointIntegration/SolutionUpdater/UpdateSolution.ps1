function RemoveSolution($solution)
{
    Write-Host "Removing SharePoint solution '$($solution.Name)'."

    if($solution.Deployed -eq $true)
    {
        Write-Host "Solution is deployed. Removing..."
        Uninstall-SPSolution -Identity:$solution.Name -Confirm:$false
        
    }

    Write-Host "Waiting for solution to have no jobs..." -NoNewline
    while($solution.JobExists){
        Write-Host "." -NoNewline
        Start-Sleep -Seconds 1
    }
    Write-Host " Done"
    
    Write-Host "Uninstalling solution..."
    Remove-SPSolution -Identity:$solution.Name -Confirm:$false
}

function InstallSolution($solutionPath)
{
    $installedSolution = Add-SPSolution -LiteralPath:$solutionPath -Confirm:$false
    Install-SPSolution -Identity:$installedSolution.Name -GACDeployment -Confirm:$false
}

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

EnsureSnapinLoaded("Microsoft.SharePoint.PowerShell")

$solutionName = 'nato cms sharepoint integration.wsp'

$title = 'NATO CMS SharePoint Solution Update'
$prompt = 'Continuing will retract and remove any installed NATO CMS SharePoint solutions. The latest version will then be installed.'
$abort = New-Object System.Management.Automation.Host.ChoiceDescription '&Abort', 'Aborts'
$continue = New-Object System.Management.Automation.Host.ChoiceDescription '&Continue', 'Continue'
$options = [System.Management.Automation.Host.ChoiceDescription[]] ($abort,$continue)
$choice = $host.ui.PromptForChoice($title,$prompt,$options,0)

if($choice -eq 0)
{
    Write-Host "Exiting..."
    Exit
}

$installedSolution = Get-SPSolution -Identity:$solutionName
if($installedSolution -ne $null)
{
    RemoveSolution($installedSolution)
}

InstallSolution("C:\Users\Ben\Documents\NATO CMS SharePoint Integration.wsp")
