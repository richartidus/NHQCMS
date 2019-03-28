---
title: "NATO - CMS Dev / Staging VM Provisioning"
---

# NATO - CMS Dev / Staging VM Provisioning

## Introduction

This document details how to set up a VM for hosting dev or staging instances of SharePoint and IIS for the NATO CMS.

> This document should NOT be used used for production instances of SharePoint or the NATO CMS software.

## Template Configuration

> This section only needs to be completed if the existing template is missing from the hypervisor. As of writing the template can be found on the borwell [vSphere](https://vmware.borwell.com/) server, under `VMs and Templates` > `vmware.borwell.com` > `Malvern` > `NATO` > `CMS SharePoint Template`.

Installing and configuring a VM for SharePoint and the NATO CMS is a time-consuming task. Because of this it is recommended to create a template with as much of the generic installation / configuration already completed.

> A template cannot be created of a fully configured VM because the host name of the VM cannot be changed after SQL Server / SharePoint is installed.

### Hardware Requirements

The VM running SharePoint and the NATO CMS must have at least the following hardware:

- CPUs: 4
- Memory: 8GB
- Storage: 100GB (Ideally stored on an SSD)
- A network adapter connected to the same network that developers will be using

### Software Requirements

Installation media of the software in this section will be required during template creation:

#### Microsoft Software

The following Microsoft software can be obtained from [My Visual Studio](https://my.visualstudio.com/downloads). A Visual Studio Enterprise subscription is required to access the site.

- Windows Server 2012 R2 with Update
  - Use a `Windows Server 2012 R2 Standard - Retail` key.
- SharePoint Server 2013 with Service Pack 1
  - Use a `SharePoint Server 2013 Standard - Static Activation Key` key.
- SQL Server 2014 Standard Edition with Service Pack 3

#### Other Software

- [Extranet Collaboration Manager 2013](http://excm2013r2.premierpointsolutions.com/home) (this can be found on the Large File Store network share at `I:\Software\SharePoint Extranet Collaboration Manager`)
- [URL Rewrite Module](https://www.iis.net/downloads/microsoft/url-rewrite) (tested with v2.1 x64)
- [Papercut](https://github.com/ChangemakerStudios/Papercut) (tested with v5.5.1, requires [.NET Framework 4.7.2](http://go.microsoft.com/fwlink/?linkid=863265))

### Template Creation

To create a new VM template perform the following steps:

1. Create or clone a VM running Microsoft Windows Server 2012 R2 with Update Standard Edition. See the [Hardware Requirements](#HardwareRequirements) section for required VM configuration.

1. Install SharePoint by performing the following steps:
    1. Disable [IE Enhanced Security Configuration](https://www.prajwaldesai.com/disable-ie-enhanced-security-in-windows-server-2012-r2/).
    1. Extract files from the installation media to a folder on the desktop.
        > Do NOT run any files directly from an ISO, as the installer reboots and the ISO gets unmounted.
    1. In the extracted folder run `prerequisiteinstaller.exe`. Follow the wizard to install software required for SharePoint.
        > The system will reboot several times - when this happens log back in and the installation will resume automatically.
    1. In the extracted folder run `setup.exe`. Follow the wizard to install SharePoint using the details below:
        - Install using a Standard edition key.
        - Perform a `Complete` installation. Do NOT perform a stand-alone installation.
        - At the end of the wizard do NOT run the Product Configuration wizard.
    1. Delete the extracted files from the installation media.

1. Install the URL Rewrite Module using default settings.

1. Install Papercut
    1. Install .NET 4.7.2 using default settings.
    1. Install Papercut using default settings.

1. Install Windows Updates:
    1. Open `Windows Update` and click `Change Settings`.
    1. Set Important Updates to `Install updates automatically` and check `Give me updates for other Microsoft products when I update Windows`. Click `OK`.
    1. Check for updates and install all important updates. Repeat this step after each reboot to ensure all important updates are installed.

1. Enable Remote Desktop on the server.

1. Ensure the network connection profile of the VM is in the Private category.
    1. Open an administrative PowerShell prompt.
    1. Run the following command: `Get-NetConnectionProfile`. Ensure `NetworkCategory` is `Private`, if it is not make a note of the `NetworkName` and run the following command: `Set-NetConnectionProfile -Name "NETWORKNAME" -NetworkCategory Private`.
    1. Close PowerShell.

1. Copy and extract the SQL Server installation media to a folder on the desktop called `SQL Server`. Do NOT install the software.

1. Create a shortcut to `SharePoint 2013 Products Configuration Wizard` on the desktop. This can be found in the Start menu.

1. Copy the Extranet Collaboration Manager installer and config files to a folder on the desktop called `SharePoint Extranet Collaboration Manager`. Do NOT install the software.

1. Install the latest [SharePoint Server 2013 cumulative update](https://docs.microsoft.com/en-us/officeupdates/sharepoint-updates#sharepoint-2013-update-history).