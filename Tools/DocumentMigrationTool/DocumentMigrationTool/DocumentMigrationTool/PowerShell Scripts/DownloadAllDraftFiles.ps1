$ErrorActionPreference = 'Stop'
Add-PSSnapin -Name 'Microsoft.SharePoint.PowerShell'

function GetAllWebs ($rootWeb) {
    $allWebs = New-Object System.Collections.ArrayList
    $allWebs.Add($rootWeb) > $null

    foreach ($subWeb in $rootWeb.Webs) {
        $allWebs.AddRange(@(GetAllWebs -rootWeb $subWeb)) > $null
    }

    return $allWebs
}

$rootWebUrl = 'http://nat001-sp-dev/nhqc3s'

$rootWeb = Get-SPWeb -Identity $rootWebUrl
Write-Host "Using root web '$($rootWeb.Name)' ($($rootWeb.Url))"

$draftRevisionsTypeId = 15001

$allWebs = GetAllWebs -rootWeb $rootWeb
