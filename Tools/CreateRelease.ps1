param([Parameter(Mandatory=$true)] [string] $NewVersion)

Write-Output ""
Write-Output "Release to create: $NewVersion"

Write-Output ""
Write-Output "Fetching remotee updates..."
Write-Output (git remote update)

Write-Output ""
$currentBranch = git rev-parse --symbolic-full-name --abbrev-ref HEAD
Write-Output "Current branch to release from: $currentBranch"

Write-Output ""
Write-Output "Checking current state of local repository..."
Write-Output (git status -uno)

Write-Output ""
$confirmation = Read-Host "Are you sure you want to create a release branch? (y/n):"
if ($confirmation -eq 'y') {

    Write-Output "Creating release branch..."
    git checkout -b release/$NewVersion

    Write-Output "Modifying version files..."
    $file = "..\TDL CaT CMS\CommonProperties.targets"
    $newVersionString = '<VersionPrefix>' + $NewVersion + '</VersionPrefix>';
    (Get-Content $file) | Foreach-Object {$_ -replace '<VersionPrefix>.*<\/VersionPrefix>', $newVersionString} | Set-Content -Encoding UTF8 $file

    $file = "..\TDL CaT CMS\SharedAssemblyInfo.cs"
    $newVersionString = '[assembly: AssemblyVersion("' + $NewVersion + '.*")]';
    (Get-Content $file) | Foreach-Object {$_ -replace '^\[assembly\: AssemblyVersion\(".+$', $newVersionString} | Set-Content -Encoding UTF8 $file

    Write-Output "Commiting changes..."
    git commit -a -m "Updated version number to $NewVersion"

}
