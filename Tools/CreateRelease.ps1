# Script to create a release branch.

param(
    [Parameter(Mandatory = $true)]
    [int]$MajorVersion,

    [Parameter(Mandatory = $true)]
    [int]$MinorVersion,

    [Parameter(Mandatory = $true)]
    [int]$PatchVersion
)

# Build version parameters into a version object.
# Doing this performs validation to make sure the passed values can be used as a .NET version number (patch == build in .NET).
$version = [Version]"$MajorVersion.$MinorVersion.$PatchVersion.*"
$shortVersion = "$($version.Major).$($version.Minor).$($version.Build)"

# Inform user of version to be created.
Write-Output ""
Write-Output "Release to create: $shortVersion"

# Check for any update from remote repositories.
Write-Output ""
Write-Output "Fetching remote updates..."
Write-Output (git remote update)

# Inform user of current branch (usually this is master).
Write-Output ""
$currentBranch = git rev-parse --symbolic-full-name --abbrev-ref HEAD
Write-Output "Current branch to release from: $currentBranch"

# Inform user of current local repository state, this must be clean before continuing.
Write-Output ""
Write-Output "Checking current state of local repository..."
Write-Output (git status -uno)

# Ask user whether to continue.
Write-Output ""
$confirmation = Read-Host "Are you sure you want to create a release branch? (y/n):"
if ($confirmation -eq 'y') {

	# Create release branch.
	Write-Output ""
    Write-Output "Creating release branch..."
    git checkout -b release/$shortVersion

	# Update CommonProperties.targets version properties.
	Write-Output ""
    Write-Output "Modifying CommonProperties.targets version file..."
    $file = "..\TDL CaT CMS\CommonProperties.targets"
    $newVersionPrefix = '<VersionPrefix>' + $shortVersion + '</VersionPrefix>';
    (Get-Content $file) | Foreach-Object {$_ -replace '<VersionPrefix>.*<\/VersionPrefix>', $newVersionPrefix} | Set-Content -Encoding UTF8 $file

	# Update SharedAssemblyInfo.cs version properties.
	Write-Output ""
	Write-Output "Modifying SharedAssemblyInfo.cs version file..."
    $assemblyInfo = "..\TDL CaT CMS\SharedAssemblyInfo.cs"
    
    ## Create regex's which will be used to remove existing version attributes.
    $assemblyVersionAttributeRegex = '^\[assembly: AssemblyVersion\(".*"\)\]'
    $assemblyInformationalVersionAttributeRegex = '^\[assembly: AssemblyInformationalVersion\(".*"\)\]'
        
    ## Create strings containing the attributes for the new version number.
	$newAssemblyVersionAttribute = "[assembly: AssemblyVersion(""$($version.ToString())"")]"
    $newAssemblyInformationalVersionAttribute = "[assembly: AssemblyInformationalVersion(""$($version.ToString())"")]"
    
    ## Load the contents of the assembly info into a string variable.
    $assemblyInfoContent = Get-Content $assemblyInfo

    ## Remove any existing version attributes.
    $assemblyInfoContent = $assemblyInfoContent | Select-String -NotMatch $assemblyVersionAttributeRegex
    $assemblyInfoContent = $assemblyInfoContent | Select-String -NotMatch $assemblyInformationalVersionAttributeRegex

    ## Append new version attributes.
    $assemblyInfoContent = $assemblyInfoContent + $newAssemblyVersionAttribute
    $assemblyInfoContent = $assemblyInfoContent + $newAssemblyInformationalVersionAttribute

    ## Save the changes back to AssemblyInfo.vb.
    $assemblyInfoContent | Set-Content $assemblyInfo -Encoding UTF8

	# Commit changes.
	Write-Output ""
    Write-Output "Commiting changes..."
    git commit -a -m "Updated version number to $shortVersion"

	# Inform user to push to start the release build process.
	Write-Output ""
    Write-Output "Release branch created. Check the commit and then push to the remote repository to start the release build process."
}

