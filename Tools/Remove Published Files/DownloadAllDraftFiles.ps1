Try
{
    $ErrorActionPreference = 'Stop'

    Start-Transcript -Path "DownloadLog.txt" -Append -NoClobber
    Write-Output "Starting download script at $(Get-Date)"

    Add-PSSnapin -Name 'Microsoft.SharePoint.PowerShell'

    # URL to NHQC3S site (e.g. http://nat001-sp-dev/nhqc3s)
    $rootWebUrl = 'URL TO NHQC3S SITE'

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

    function GetAllRootFiles([Microsoft.SharePoint.SPList[]]$Lists) {
        $allFiles = New-Object System.Collections.ArrayList

        foreach ($list in $Lists) {
            $allFiles.AddRange(@($list.RootFolder.Files)) > $null
        }

        return $allFiles
    }

    function DownloadFiles([Microsoft.SharePoint.SPFile[]]$Files){
        $downloadFolder = New-Item "C:\DownloadedFiles" -ItemType Directory -Force

        foreach ($file in $Files) {
            Write-Output "Downloading file $file"
            $destinationFile = ($downloadFolder.FullName + "\" + $file.Name)
            $fileBinary = $file.OpenBinary()
            $fileStream = New-Object System.IO.FileStream($destinationFile), Create
            $writer = New-Object System.IO.BinaryWriter($fileStream)
            $writer.write($fileBinary)
            $writer.Close()
            Write-Output "Done"
        }
    }

    $rootWeb = Get-SPWeb -Identity $rootWebUrl
    Write-Output "Using root web '$($rootWeb.Name)' ($($rootWeb.Url))"

    $draftRevisionsTypeId = 15001

    Write-Output "Looking for all subwebs in $($rootWeb.Title)..."
    $allWebs = GetAllWebs -rootWeb $rootWeb
    Write-Output "Found $($allWebs.Count) webs."

    Write-Output "Looking for lists in $($allWebs.Count) webs..."
    $allLists = GetAllLists -webs $allWebs
    Write-Output "Found $($allLists.Count) lists."

    Write-Output "Looking for draft lists in $($allLists.Count) lists..."
    $draftLists = GetListsOfTemplateType -lists $allLists -templateType $draftRevisionsTypeId
    Write-Output "Found $($draftLists.Count) draft lists."

    Write-Output "Looking for root level files in $($draftLists.Count) draft lists..."
    $draftFiles = GetAllRootFiles -Lists $draftLists
    Write-Output "Found $($draftFiles.Count) draft files..."

    DownloadFiles($draftFiles)

    Write-Output "Finished script at $(Get-Date)"
}
Finally
{
    Stop-Transcript
}
