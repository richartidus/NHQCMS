param([Parameter(Mandatory=$true)] [string] $NewVersion)

Write-Output "Release to create: $NewVersion"

Write-Output "Checkout master..."
git checkout master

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
