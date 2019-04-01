---
title: "NATO - CMS Dev / Staging VM Provisioning"
---

# NATO - CMS Dev / Staging VM Provisioning

## Introduction

This document details how to set up a VM for hosting dev or staging instances of SharePoint and IIS for the NATO CMS.

> This document should NOT be used used for production instances of SharePoint or the NATO CMS software.

## Template Configuration

> Template configuration only needs to be completed if the existing template is missing from the hypervisor. If a template already exists skip to the **Provisioning VM from Template** section. As of writing the template can be found on the borwell [vSphere](https://vmware.borwell.com/) server, under `VMs and Templates` > `vmware.borwell.com` > `Malvern` > `NATO` > `CMS SharePoint Template`.

Installing and configuring a VM for SharePoint and the NATO CMS is a time-consuming task. Because of this it is recommended to create a template with as much of the generic installation / configuration already completed.

> A template cannot be created of a fully configured VM because the host name of the VM cannot be changed after SQL Server / SharePoint is installed.

### Hardware Requirements

The VM running SharePoint and the NATO CMS must have at least the following hardware:

- CPUs: 4
- Memory: 7GB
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

Once the above steps have been completed the VM should be shut down and converted to a template, ready to be cloned in the following section.

## Provisioning VM from Template

The following steps should be followed to clone and configure a new VM for SharePoint and the NATO CMS software.

1. Log in to [vSphere](https://vmware.borwell.com/ui/). Create a new VM from the template, naming it as the hostname you want to use. Store the VM in the NATO folder in vSphere. Use the esxi-nato.office.borwell.com compute resource. All other settings can be left on defaults.

1. Start the created VM. Change the computer name to the name of the VM and reboot.
    > At this point you should be able to ping from your development computer to the VM by the computer's host name (e.g. `ping sp-nat001-stage`). If you cannot ping the server by host name from your computer you may need to contact a network administrator to configure IP addresses / DNS entries for the VM.
    > At this point you should use Remote Desktop to control the VM to allow for easier control of the server.

1. Install SQL Server 2014:
    1. Open the `SQL Server` folder on the desktop and run `setup.exe`.
    1. Click `Installation` > `New SQL Server stand-alone installation or add feature to an existing installation`.
    1. Click Next on the `Product Key` page.
    1. Accept the license agreement and click Next.
    1. Using the default values continue clicking Next until you reach the `Feature Selection` page.
    1. Check the `Database Engine Services` and `Management Tools - Complete` features. Click Next.
    1. Using the default values continue clicking Next until you reach the `Database Engine Configuration` page.
    1. Click `Add Current User`. Click Next.
    1. Click Install and wait for the installation to finish.
    1. Click Close. Close `SQL Server Installation Center`.
    1. Delete the `SQL Server` folder from the desktop.
    > You may want to pin SQL Server 2014 Management Studio to the task bar at this point.

1. Configure SharePoint farm:
    > You should shut down and create a snapshot of the VM before continuing. This will make it easier to revert if any issues occur during SharePoint configuration.
    1. Open the `SharePoint 2013 Management Shell` for the start menu.
    1. Run `New-SPConfigurationDatabase` and use the following values:
        - DatabaseName: SharePoint_Config
        - DatabaseServer: Computer name of the VM
        - FarmCredentials:
            - Username: COMPUTERNAMEHERE\Administrator
            - Password: Administrator password
        - Passphrase: Administrator password
        > At this point it will look like the command has frozen. Wait a few minutes, it takes a while to create the configuration databases.
    1. Exit the management shell.
    1. Run `SharePoint 2013 Products Configuration Wizard` on the desktop.
    1. Click Next then Yes.
    1. Ensure `Do not disconnect from this server farm` is selected. Click Next.
    1. Using the default values click Next.
    1. On the `Completing the SharePoint Products Configuration Wizard` page make a note of the `Central Administration URL`. Click Next.
    1. After configuration completes click Finish and wait for the Central Administration site to load.
    1. On the `Help Make SharePoint Better` screen click No and OK.
    1. Click `Start the Wizard`.
    1. Set `Service Account` to `Use existing managed account`. Leave all other settings on defaults and click Next.
        > Ignore the `This shouldn't take long.` message - it is a lie. Wait a few minutes for configuration to complete. Do NOT reload the page, it will eventually refresh on it's own.
    1. An error will be shown about the Search Service Application. This can be resolved later. Click Next.
    1. On the Create Site Collection page click Skip.
    1. Click Finish. Close the browser.
    1. Open the following folder: `C:\Program Files\Microsoft Office Servers\15.0\Data\Office Server`.
    1. Open the properties of the folder starting with `Analytics_`. Go to `Sharing` > `Advanced Sharing`.
    1. Tick `Share this folder` and click `Permissions`.
    1. Click `Add...` and add the COMPUTERNAMEHERE\Administrator account. Give the account Full Control permissions.
    1. Click `Add...` and add the COMPUTERNAMEHERE\WSS_ADMIN_WPG group. Give the group Full Control permissions.
    1. Click `OK` on all open property windows.
    1. Open `SharePoint 2013 Central Administration` from the start menu. Click `Configuration Wizards`.
    1. Launch the Farm Configuration Wizard. Click `Start the Wizard`. Leave all values on defaults and click Next.
        > Ignore the `This shouldn't take long.` message - it is a lie. Wait a few minutes for configuration to complete. Do NOT reload the page, it will eventually refresh on it's own.
    1. On the `Create Site Collection` page click Skip. Click `Finish`.
    1. Navigate to `Application Management` > `Manage web applications`. Select the `SharePoint - 80` application and click on the icon part of the `Delete` button.
    1. In `Delete Web Application` set both options to `Yes`. Click `Delete` followed by `OK`.
        > The message box will close and `Delete Web Application` will stay on the screen with no feedback shown. Do NOT click anything - the site is deleting and the page will eventually reload.
    1. The SharePoint farm is now configured.
    > At this point you should shut down and create a snapshot of the VM. This will make it easier to revert if any issues occur during the Install Guide.

1. Perform Install Guide:
    1. Obtain a copy of the build of the CMS you want to deploy to the VM. This can be found in Jenkins. Copy and extract the build artefacts to the desktop of the VM.
    1. Open an administrative PowerShell prompt and run the following: `Set-ExecutionPolicy Unrestricted`.
    1. Follow the instructions in the Install Guide (GUIDE_INSTALL.md) to complete configuration. Start the installation from the `Install the 'NATO CMS SharePoint Integration' package` section, and stop before `Migrate the DLWG databases`.
    > When configuring Extranet Collaboration Manager (ExCM) the installation and configuration files can be found on the desktop of the VM.

At this point provisioning of the VM is complete. A snapshot of the fully configured VM should be taken so it can be easily reverted to a known good state in the future.
