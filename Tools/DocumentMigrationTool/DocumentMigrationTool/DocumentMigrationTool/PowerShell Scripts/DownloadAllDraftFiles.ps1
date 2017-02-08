$ErrorActionPreference = 'Stop'
Add-PSSnapin -Name 'Microsoft.SharePoint.PowerShell'

function GetAllWebs ([Microsoft.SharePoint.SPWeb]$rootWeb) {
    $allWebs = New-Object System.Collections.ArrayList
    $allWebs.Add($rootWeb) > $null

    foreach ($subWeb in $rootWeb.Webs) {
        $allWebs.AddRange(@(GetAllWebs -rootWeb $subWeb)) > $null
    }

    return $allWebs
}

function GetAllLists ([Microsoft.SharePoint.SPWeb[]]$webs) {

    $allLists = New-Object System.Collections.ArrayList

    foreach($web in $webs)
    {
        $allLists.AddRange(@($web.Lists)) > $null
    }

    return $allLists
}

function GetListsOfTemplateType([Microsoft.SharePoint.SPList[]]$lists, [int]$templateType) {
    $listsOfType = New-Object System.Collections.ArrayList

    foreach ($list in $lists) {
        if ($list.BaseTemplate -eq $templateType) {
            $listsOfType.Add($list) > $null
        }
    }

    return $listsOfType
}

$rootWebUrl = 'http://nat001-sp-dev/nhqc3s'

$rootWeb = Get-SPWeb -Identity $rootWebUrl
Write-Host "Using root web '$($rootWeb.Name)' ($($rootWeb.Url))"

$draftRevisionsTypeId = 15001

Write-Host "Looking for all subwebs in $($rootWeb.Title)..."
$allWebs = GetAllWebs -rootWeb $rootWeb
Write-Host "Found $($allWebs.Count) webs."

Write-Host "Looking for lists in $($allWebs.Count) webs..."
$allLists = GetAllLists -webs $allWebs
Write-Host "Found $($allLists.Count) lists."

Write-Host "Looking for draft lists in $($allLists.Count) lists..."
$draftLists = GetListsOfTemplateType -lists $allLists -templateType $draftRevisionsTypeId
Write-Host "Found $($draftLists.Count) draft lists."

$a = "a"