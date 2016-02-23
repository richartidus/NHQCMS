$url = "URL TO TOP-LEVEL CMS SITE"
$subsites = ((Get-SPWeb $url).Site).allwebs | ?{ $_.url -like $url + "/*" }

foreach($subsite in $subsites) { Remove-SPWeb $subsite.url -Confirm: $false }
