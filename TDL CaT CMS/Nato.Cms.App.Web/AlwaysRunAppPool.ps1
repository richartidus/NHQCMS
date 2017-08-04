# Script configures the CMS App Web app pool to always run on an IIS server.
# This is required so background tasks can run at the correct time.
Import-Module WebAdministration

$WebSiteName = "CMS App Web"
$WebSiteFullName = "IIS:\Sites\" + $WebSiteName
$ApplicationPool = Get-Item $WebSiteFullName | Select-Object applicationPool
$ApplicationPoolFullName = "IIS:\AppPools\" + $ApplicationPool.applicationPool

Write-Host "Setting AlwaysRunning on $ApplicationPoolFullName"

Set-WebConfiguration -Filter '/system.applicationHost/serviceAutoStartProviders' -Value (@{Name="ApplicationPreload";Type="Nato.Cms.App.Web.App_Start.ApplicationPreload, Nato.Cms.App.Web"})
Set-ItemProperty $WebSiteFullName -Name applicationDefaults.serviceAutoStartEnabled -Value True
Set-ItemProperty $WebSiteFullName -Name applicationDefaults.serviceAutoStartProvider -Value 'ApplicationPreload'
Set-ItemProperty $ApplicationPoolFullName -Name autoStart -Value True
Set-ItemProperty $ApplicationPoolFullName -Name startMode -Value 1 #1 = AlwaysRunning, 0 = OnDemand

Write-Host "Done"