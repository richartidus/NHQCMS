---
title: "NATO - CMS: Install Guide"
---

# NATO - CMS: Install Guide

## Introduction

This document contains instructions on how to install/upgrade the NHQC3S CMS application, referred to as the CMS here on in, on to the NATO server infrastructure.

## Dependencies

### Server Applications

The following server applications are required to install the CMS:

- Microsoft SharePoint Server 2016 instance
  - [SharePoint 2016 Update KB4464594](https://support.microsoft.com/kb/4464594) or later to be installed.
  - Extranet Collaboration Manager license for configuration later in the deployment procedure.
- Microsoft IIS instance (v10.0 or higher)
- Microsoft SQL Server database instance (2016 or higher)
- SMTP server

All Microsoft applications must be running on Windows Server 2016 Standard or higher.

### Resources

The following resources are required to install the CMS:

- CMS Installer Package (provide by borwell Ltd)
- DLWGCMDB database backup (provide by DLSS)
- DLWGVoting database backup (provide by DLSS)
- DLWG documents backup (provide by DLSS)

### CMS Installer Package

The CMS Installer Package contains the following folders:

- CMS Installer for SharePoint
  - This contains the files required to install the CMS SharePoint application
- CMS Installer for IIS
  - This contains the files required to install the CMS IIS application
- CMS Migration Tooling
  - SQL Scripts
    - This contains the SQL scripts required to migrate the existing DLWG databases into the CMS
  - Document Migration Tool
    - This contains the application required to migrate the existing DLWG document into the CMS

## Installation Instructions

The following should be carried out in the order as laid out in this document.

We recommend that you perform a full backup of all server instances before continuing with the installation of the CMS.

**NOTE: If you have already installed the CMS application and want to perform an upgrade, please use the 'Upgrade Instructions' section instead.**

### Create Active Directory account

An active directory account is required to run the CMS. This account will be used to run the application pool on the IIS server and gain access to the database instance.

- Create an Active Directory account for the CMS. This account does not need any additional permissions at this time.

### Install the 'NATO CMS SharePoint Integration' package

The 'NATO CMS SharePoint Integration' package provides the resources required by the CMS, including document, list and site templates:

1. Log in to the SharePoint 2016 server via Remote Desktop. An account with administrative permissions on the SharePoint farm must be used.

1. Copy the 'CMS Installer Package' onto the server and extract it.

1. Open the 'SharePoint 2016 Management Shell' and navigate to the 'CMS Installer for SharePoint' folder within the extracted 'CMS Installer Package'.

1. Run the following command to install the 'NATO CMS SharePoint Integration': ```.\UpdateSolution.ps1```

1. Check that the installation was successfully deployed by logging into the SharePoint 2016 Central Administration and navigating to the System Settings -> NATO CMS SharePoint Integration -> View CMS SharePoint Integration Versions

### Setup the SharePoint Web Application and Site Collection

The CMS requires a SharePoint Web Application and Site Collection to be created, and to have the Extranet Collaboration Manager (ExCM) software configured on it.

When configuring the SharePoint Web Application ensure that:

- When setting the properties of the new Web Application the "Word Automation Services" connection must be enabled. This can be verified and set in the "Service Application Connections" section of the web application properties.

- Once the Web Application has been created, perform the following steps:

    1. Log in to SharePoint 2016 Central Administration and navigate to the Application Management -> Manage Web Applications screen.

    1. Select the Web Application created for the CMS.

    1. Select the drop-down on the General Settings button and select Resource Throttling.

    1. Change the List View Threshold to 30000000.

    1. Click OK.

- When creating the root site collection use the Team Site template.

Once the SharePoint Web Application and Site Collection has been created and ExCM has been configured on it, the following additional steps are required:

- An Extranet system account needs to be created. Make a note of the username / password of this account for use later in the deployment process.

- Ensure that the system account created above is added as a site collection administrator.

### Create the SharePoint NHQC3S top-level site

The CMS requires a top-level site to be created for the NHQC3S using the 'NATO CMS Top-Level Site' template:

1. Navigate to the SharePoint team site created previously. Log in using an account with administrative privileges.

1. Navigate to the 'Site Settings', then to 'Site collection features'. Ensure the "NATO CMS SharePoint Site Integration" and "NATO CMS SharePoint DGWM Integration" features are active. If not, activate them.

1. Navigate to Site Contents and then click 'new subsite'.

1. Create a new site with:
    - Title set to 'NHQC3S'
    - URL name set to 'NHQC3S'
    - Template Selection set to 'NATO CMS Top-Level Site', under the 'NATO CMS' section.
    - Leave the rest of the settings and click "Create".

### Setup the CMS database permissions for Extranet Collaboration Manager

The active directory account created for the CMS needs to be given permission to access the Extranet Collaboration Manager database:

1. Log in to the SQL server hosting the Extranet Directory database using SQL Management Studio.

1. Navigate to Security -> Users within the Extranet Directory database. Right-click the Users folder and select 'New User...'

1. In the dialog select "Windows user" as the User type.

1. Enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) into the user name and login name.

1. On the Membership page of the dialog ensure the user has all of the roles that begin with "aspnet_".

1. Click OK.

### Create the CMS database

The CMS requires a SQL database instance to be created:

1. Log in to the SQL server that will be hosting the CMS database using SQL Management Studio.

1. In Management Studio right-click databases and select "New Database…"

1. The database can be created with any name. In this documentation the name "CMS" will be used.

1. No other setting need to be changed. Click OK to create the database.

1. Navigate to Security -> Users within the created CMS database. Right-click the Users folder and select 'New User...'

1. In the dialog select "Windows user" as the User type.

1. Enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) into the user name and login name.

1. On the Membership page of the dialog ensure the user has the following roles:
    - db_datareader
    - db_datawriter
    - db_ddladmin

1. Click OK.

### Setup the IIS server

The CMS requires an IIS server to be configured:

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

1. Open the Server Manager and start the Add Roles and Features Wizard

1. On the Server Roles page add the 'Web Server (IIS)' roles and ensure the following sub-roles are ticked:
    - Web Server
      - Application Development
        - .NET Extensibility 4.6
        - ASP.NET 4.6
        - ISAPI Extensions
        - ISAPI Filters
    - Management Tools

1. On the Features page ensure that the the following features are ticked:
    - .NET Framework 4.6 Features
      - ASP.NET 4.6

1. Complete the Add Role wizard.

1. Right-click the Start button, click 'Run', enter 'lusrmgr.msc' and click OK.

1. Navigate to the Groups folder, double-click the IIS_IUSRS group, and click "Add…"

1. Enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) and click OK.

1. Click OK on the group properties dialog and then close the Local Users and Groups management console.

1. Install the [.NET Framework 4.8 Runtime](https://dotnet.microsoft.com/download/dotnet-framework/net48).

1. Install the [Microsoft URL Rewrite extension](http://www.iis.net/downloads/microsoft/url-rewrite).

1. Install the [Microsoft Web Deploy extension](http://www.iis.net/downloads/microsoft/web-deploy).

1. Right-click the Start button, click 'Run', enter 'services.msc' and click OK.

1. Ensure the **Windows Process Activation Service** and the **World Wide Web Publishing Service** both have the **Automatic** startup type.

1. Close Services.

1. Open the IIS Manager and remove any default sites from IIS.

1. Create the site for the CMS by right-clicking the 'Sites' folder and select 'Add website…'. The site name must be set to 'CMS App Web'. The application pool should also be left as CMS App Web. Ensure that the "Start Website immediately" checkbox is unselected. Any other settings can be set to your required options (however enabling HTTPS/SSL is strongly recommended). Click OK.

1. Go to the Application Pools page, right-click the CMS App Web pool and select 'Advanced Settings…', find the Identity property and select it. Then click the button on the right to open the Application Pool Identity dialog, select "Custom account" and then click the "Set…" button. In the User name box enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) and the password, then click OK.

1. Click OK on the Application Pool Identity and Advanced Settings dialogs.

1. Right-click the CMS App Web pool and select 'Stop' (if available), then 'Recycle…', then 'Start'.

1. Go to the Sites page and select the CMS App Web site. In the actions side bar click 'Stop' (if available), then 'Start'.

1. Ensure that the IIS server trusts the SharePoint servers SSL certificate (if using HTTPS) by opening Internet Explorer and navigate to the SharePoint Team Site created previously. Ensure that no certificate warnings were shown when navigating to the site. If there was a certificate warning the server must be configured to trust the certificate used by the SharePoint site.

### Install the 'Nato.Cms.App.Web.deploy' package

The 'Nato.Cms.App.Web.deploy' package provides the ASP.NET application required by the CMS.

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

1. Copy the 'CMS Installer Package' onto the server and extract it.

1. Open the 'Command Prompt' and navigate to the 'CMS Installer for IIS' folder within the extracted 'CMS Installer Package'.

1. Run the following command to install the 'Nato.Cms.App.Web.deploy': ```Nato.Cms.App.Web.deploy.cmd /y```

1. Open the IIS Manager, then 'Sites' and the right click on the 'CMS App Web' and click 'Explore'

1. Rename the 'Private.ConnectionStrings.config.sample' to 'Private.ConnectionStrings.config'. Then open the file in a text editor and modify the following values:
    - ```CMS_DB_SERVER``` The server name of the SQL server hosting the CMS database instance
    - ```CMS_DB_NAME``` The name of the CMS database instance
    - ```EXTRANET_DB_SERVER``` The server name of the SQL server hosting the Extranet Collaboration Manager database instance

1. Rename the 'Private.AppSettings.config.sample' to 'Private.AppSettings.config'. Then open the file in a text editor and modify the following values:
    - ```ROOT_URL``` The URL to the root of the web application. This must not include the trailing slash (e.g. `https://customers.borwell.com/nato/cms`)
    - ```SHAREPOINT_NHQC3S_URL``` The URL to the SharePoint site collection created previous, with '/NHQC3S' appended to the end. For example if the team site was created at the address: `https://example.borwell.com`, the value in this field would need to be `https://example.borwell.com/NHQC3S/`
    - ```CMS_System_ACCOUNT_USERNAME``` The username of the account created during the ExCM setup
    - ```CMS_System_ACCOUNT_PASSWORD``` The password of the account created during the ExCM setup
    - ```LOG_FOLDER``` The folder which fill contain a log file should the database logging fail.  This must not include the trailing slash (e.g. C:\Logs\NCMS)
    - ```SMTP_SERVER_NAME``` The address of the SMTP server to be used to send system emails
    - ```MAIL_NO_REPLY_ADDRESS``` The email address that will be used to send system emails from (e.g. noreply@borwell.com)

1. Open an administration PowerShell prompt, cd to the 'CMS Installer Package' folder and run the AlwaysRunAppPool.ps1 script.

1. Open the 'Command Prompt' and navigate to 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'

1. Run the following command to grant the active directory account created for the CMS access to the web.config encryption key (replace DOMAIN\CMS_Account with the actual full domain name of the active directory account):

    ```aspnet_regiis –pa "NetFrameworkConfigurationKey" "DOMAIN\CMS_Account"```

1. Run the following command to encrypt the connectionStrings section of the web.config file:

    ```aspnet_regiis -pe "connectionStrings" -site "CMS App Web" -app "/"```

1. Run the following command to encrypt the appSettings section of the web.config file:

    ```aspnet_regiis -pe "appSettings" -site "CMS App Web" -app "/"```

1. Run the following command to restart the IIS site:

    ```iisreset```

1. Remove the 'Private.AppSettings.config' file, as the content of this file is encrypted into the 'Web.config' file.

1. Open Internet Explorer and navigate to the CMS App Web site `http://localhost`. At the log in screen click 'Request Access', which may take some time initially as the database instance of the CMS is initialised. Then close Internet Explorer.

### Migrate the DLWG databases

The CMS requires the existing DLWG databases to migrated into the CMS database instance:

1. Log in to the SQL server that will be hosting the CMS database using SQL Management Studio.

1. In Management Studio right-click databases and select "Restore Database…"

1. Restore the DLWGCMDB and DLWGVoting database backups provide by DLSS.

1. Click 'Open File', navigate to the 'CMS Migration Tooling' -> 'SQL Scripts' folder within the extracted 'CMS Installer Package' and select all of the .sql files to open.

1. Select the '1 InstallationAndMigrationScript.sql' script and execute it.

1. Select the '2 NTDLIPMigrationScript.sql' script and execute it.

1. Select the '3 DGWMUpdateScript.sql' script and execute it.

1. Verify the data has migrated by opening the CMS database and viewing data in the Document table.

1. If successful the DLWGCMDB and DLWGVoting databases can be dropped and removed.

### Migrate the DLWG documents

The CMS requires the existing DLWG documents to migrated into the CMS SharePoint instance:

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

1. Open Explorer and navigate to the 'CMS Migration Tooling' -> 'Document Migration Tool' folder within the extracted 'CMS Installer Package'.

1. Rename the 'Private.ConnectionStrings.config.sample' to 'Private.ConnectionStrings.config'. Then open the file in a text editor and modify the following values:
    - ```CMS_DB_SERVER``` The server name of the SQL server hosting the CMS database instance
    - ```CMS_DB_NAME``` The name of the CMS database instance
    - ```EXTRANET_DB_SERVER``` The server name of the SQL server hosting the Extranet Collaboration Manager database instance

1. Rename the 'Private.AppSettings.config.sample' to 'Private.AppSettings.config. Then open the file in a text editor and modify the following values:
    - ```SHAREPOINT_NHQC3S_URL``` The URL to the SharePoint site collection created previous, with '/NHQC3S' appended to the end. For example if the team site was created at the address: `https://example.borwell.com`, the value in this field would need to be `https://example.borwell.com/NHQC3S/`
    - ```CMS_System_ACCOUNT_USERNAME``` The username of the account created during the ExCM setup
    - ```CMS_System_ACCOUNT_PASSWORD``` The password of the account created during the ExCM setup
    - ```Documents_Root_Folder``` The folder containing the documents from the CMDB to migrate (can be left as a blank string if there are no documents to migrate).
    - ```INITIAL_USER_NAME``` The username (email address) that will be used to create the initial user account for the CMS.
    - ```INITIAL_USER_PASSWORD``` The password that will be used for the initial user account for the CMS.

1. Run DocumentMigrationTool.exe. The tool will configure the required SharePoint sites, migrate the documents and create an initial user account. Type 'M' to start the migration and type 'Y' to confirm.

### Optional: Setup Load Balancing

The CMS application can be installed within a Web Farm, allowing for multiple instances of the application to be installed which can be load balanced.

On the first IIS application instance, please perform the following steps to ensure load balancing works correctly:

1. Open a command prompt and navigate to `C:\Windows\Microsoft.NET\Framework\v4.0.30319`

1. Run the following command to setup the SQL Session State database:

    `aspnet_regsql -ssadd -S CMS_DB_SERVER -sstype p -U DOMAIN\CMS_Account -P PASSWORD`

1. Open `IIS Manager`, select the 'CMS App Web' site and then click on `Advanced Settings...` in the right-hand context menu.

1. In the `ID` field, set the value to a number (eg: 8000) and then click `OK` to confirm. Note this number, as we will need to use the same number on the other instances.

1. Under the `ASP.NET` header, click on `Machine Key` and untick the `Automatically generate at runtime` and `Generate a unique key for each application` for both the `Validation key` and `Decryption key` settings. Then click `Generate Keys` in the right-hand context menu and then click `Apply`. Note the `Validation key` and `Decryption key` values, as we will need to use the same values on the other instances.

1. Select the 'CMS App Web' site. Under the `ASP.NET` header, click on `Session State` and choose the `SQL Server` option. Set the `Connection string` value to `Data Source=CMS_DB_SERVER; Integrated Security=True` and then click `Apply`.

1. Run the following command to restart the IIS site:

    ```iisreset```

On the other IIS application instances, please perform the following steps to ensure load balancing works correctly:

1. Open `IIS Manager`, select the 'CMS App Web' site and then click on `Advanced Settings...` in the right-hand context menu.

1. In the `ID` field, set the value to the same number set on the first instance (eg: 8000) and then click `OK` to confirm.

1. Under the `ASP.NET` header, click on `Machine Key` and untick the `Automatically generate at runtime` and `Generate a unique key for each application` for both the `Validation key` and `Decryption key` settings. Then set the `Validation key` and `Decryption key` values using the first instance details and then click `Apply`.

1. Select the 'CMS App Web' site. Under the `ASP.NET` header, click on `Session State` and choose the `SQL Server` option. Set the `Connection string` value to `Data Source=CMS_DB_SERVER; Integrated Security=True` and then click `Apply`.

1. Run the following command to restart the IIS site:

    ```iisreset```

Now setup your load balancer and test to ensure that the session state is maintained across the IIS instances as they change.

### Final steps

The CMS installation is complete. You can now open Internet Explorer and navigate to the CMS application web site. The initial account created by the Document Migration Tool can be used to log into the system.

## Upgrade Instructions

The following should be carried out in the order as laid out in this document.

> We recommend that you perform a full backup of all server instances before continuing with the upgrade of the CMS.

### Upgrade the 'NATO CMS SharePoint Integration' package

The 'NATO CMS SharePoint Integration' package provides the resources required by the CMS, including document, list and site templates:

1. Log in to the SharePoint 2016 server via Remote Desktop. An account with administrative permissions on the SharePoint farm must be used.

1. Copy the 'CMS Installer Package' onto the server and extract it.

1. Open the 'SharePoint 2016 Management Shell' and navigate to the 'CMS Installer for SharePoint' folder within the extracted 'CMS Installer Package'.

1. Run the following command to install the 'NATO CMS SharePoint Integration': ```.\UpdateSolution.ps1```

1. Check that the upgrade was successfully deployed by logging into the SharePoint 2016 Central Administration and navigating to the System Settings -> Farm Management -> Manage farm solutions.

### Upgrade the 'Nato.Cms.App.Web.deploy' package

The 'Nato.Cms.App.Web.deploy' package provides the ASP.NET application required by the CMS.

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

1. Copy the 'CMS Installer Package' onto the server and extract it.

1. Open the 'Command Prompt' and navigate to the 'CMS Installer for IIS' folder within the extracted 'CMS Installer Package'.

1. Run the following command to upgrade the 'Nato.Cms.App.Web.deploy': ```Nato.Cms.App.Web.deploy.cmd /y```

1. Open the IIS Manager, then 'Sites' and then click on the 'CMS App Web' site. In the `Features View` in the center of the screen check the `IIS` section for a `URL Rewrite` option. If the option is missing, install the [Microsoft URL Rewrite extension](http://www.iis.net/downloads/microsoft/url-rewrite). Once installed close and re-open IIS Manager.

1. [Ensure .NET Framework 4.8 is installed](https://docs.microsoft.com/en-us/dotnet/framework/migration-guide/how-to-determine-which-versions-are-installed). If not then install the [.NET Framework 4.8 Runtime](https://dotnet.microsoft.com/download/dotnet-framework/net48).

1. In IIS Manager click 'Sites' and then right click on the 'CMS App Web' and click 'Explore'

1. Rename the 'Private.AppSettings.config.sample' to 'Private.AppSettings.config'. Then open the file in a text editor and modify the following values:
    - ```ROOT_URL``` The URL to the root of the web application. This must not include the trailing slash (e.g. `https://customers.borwell.com/nato/cms`)
    - ```SHAREPOINT_NHQC3S_URL``` The URL to the SharePoint site collection created previous, with '/NHQC3S' appended to the end. For example if the team site was created at the address: `https://example.borwell.com`, the value in this field would need to be `https://example.borwell.com/NHQC3S/`
    - ```CMS_System_ACCOUNT_USERNAME``` The username of the account created during the ExCM setup
    - ```CMS_System_ACCOUNT_PASSWORD``` The password of the account created during the ExCM setup
    - ```LOG_FOLDER``` The folder which fill contain a log file should the database logging fail.  This must not include the trailing slash (e.g. C:\Logs\NCMS)
    - ```SMTP_SERVER_NAME``` The address of the SMTP server to be used to send system emails
    - ```MAIL_NO_REPLY_ADDRESS``` The email address that will be used to send system emails from (e.g. noreply@borwell.com)

1. Open an administration PowerShell prompt, cd to the 'CMS Installer Package' folder and run the AlwaysRunAppPool.ps1 script.

1. Open the 'Command Prompt' and navigate to 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'

1. Run the following command to encrypt the appSettings section of the web.config file:

    ```aspnet_regiis -pe "appSettings" -site "CMS App Web" -app "/"```

1. Run the following command to restart the IIS site:

    ```iisreset```

1. Remove the 'Private.AppSettings.config' file, as the content of this file is encrypted into the 'Web.config' file.

1. Check that the upgrade was successfully deployed by logging into the CMS App Web site.

### Optional: Reconfigure Load Balancing

If the CMS application is setup behind a load balancer, you will need to reconfigure the following settings as they are lost during a CMS application upgrade:

For each IIS application instances, please perform the following steps to ensure load balancing works correctly:

1. Open `IIS Manager`, select the 'CMS App Web' site.

1. Under the `ASP.NET` header, click on `Machine Key` and untick the `Automatically generate at runtime` and `Generate a unique key for each application` for both the `Validation key` and `Decryption key` settings. Then set the `Validation key` and `Decryption key` values using the first instance details and then click `Apply`.

1. Select the 'CMS App Web' site. Under the `ASP.NET` header, click on `Session State` and choose the `SQL Server` option. Set the `Connection string` value to `Data Source=CMS_DB_SERVER; Integrated Security=True` and then click `Apply`.

1. Run the following command to restart the IIS site:

    ```iisreset```

Now test to ensure that session state is maintained across the IIS instances as they change.

### Final upgrade steps

The CMS upgrade is complete. You can now open Internet Explorer and navigate to the CMS application web site.

## Rollback Instructions

The following should be carried out in the order as laid out in this document.

> To rollback the CMS the backups taken at the start of the upgrade procedure are required.

### Rollback the 'NATO CMS SharePoint Integration' package

Restore the backup of the SharePoint instance taken at the start of the upgrade procedure.

### Rollback the 'Nato.Cms.App.Web.deploy' package

The 'Nato.Cms.App.Web.deploy' package provides the ASP.NET application required by the CMS.

> The previous version of the 'CMS Installer Package' will be required to rollback the package.

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

1. Copy the previous version of the 'CMS Installer Package' onto the server and extract it.

1. Open the 'Command Prompt' and navigate to the 'CMS Installer for IIS' folder within the extracted 'CMS Installer Package'.

1. Run the following command to rollback the 'Nato.Cms.App.Web.deploy': ```Nato.Cms.App.Web.deploy.cmd /y```

1. Open the IIS Manager, then 'Sites' and the right click on the 'CMS App Web' and click 'Explore'

1. Rename the 'Private.AppSettings.config.sample' to 'Private.AppSettings.config'. Then open the file in a text editor and modify the following values:
    - ```ROOT_URL``` The URL to the root of the web application. This must not include the trailing slash (e.g. `https://customers.borwell.com/nato/cms`)
    - ```SHAREPOINT_NHQC3S_URL``` The URL to the SharePoint site collection created previous, with '/NHQC3S' appended to the end. For example if the team site was created at the address: `https://example.borwell.com`, the value in this field would need to be `https://example.borwell.com/NHQC3S/`
    - ```CMS_System_ACCOUNT_USERNAME``` The username of the account created during the ExCM setup
    - ```CMS_System_ACCOUNT_PASSWORD``` The password of the account created during the ExCM setup
    - ```LOG_FOLDER``` The folder which fill contain a log file should the database logging fail.  This must not include the trailing slash (e.g. C:\Logs\NCMS)
    - ```SMTP_SERVER_NAME``` The address of the SMTP server to be used to send system emails
    - ```MAIL_NO_REPLY_ADDRESS``` The email address that will be used to send system emails from (e.g. noreply@borwell.com)

1. Open an administration PowerShell prompt, cd to the 'CMS Installer Package' folder and run the AlwaysRunAppPool.ps1 script.

1. Open the 'Command Prompt' and navigate to 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'

1. Run the following command to encrypt the appSettings section of the web.config file:

    ```aspnet_regiis -pe "appSettings" -site "CMS App Web" -app "/"```

1. Run the following command to restart the IIS site:

    ```iisreset```

1. Remove the 'Private.AppSettings.config' file, as the content of this file is encrypted into the 'Web.config' file.

1. Open SQL Server Management Studio. Restore the backup of the CMS database that was taken at the start of the upgrade procedure.

1. Check that the rollback was successfully deployed by logging into the CMS App Web site.

### Optional: Rollback Load Balancing

If the CMS application is setup behind a load balancer, you will need to reconfigure the following settings as they are lost during a CMS application rollback:

For each IIS application instances, please perform the following steps to ensure load balancing works correctly:

1. Open `IIS Manager`, select the 'CMS App Web' site.

1. Under the `ASP.NET` header, click on `Machine Key` and untick the `Automatically generate at runtime` and `Generate a unique key for each application` for both the `Validation key` and `Decryption key` settings. Then set the `Validation key` and `Decryption key` values using the first instance details and then click `Apply`.

1. Select the 'CMS App Web' site. Under the `ASP.NET` header, click on `Session State` and choose the `SQL Server` option. Set the `Connection string` value to `Data Source=CMS_DB_SERVER; Integrated Security=True` and then click `Apply`.

1. Run the following command to restart the IIS site:

    ```iisreset```

Now test to ensure that session state is maintained across the IIS instances as they change.

### Final rollback steps

The CMS rollback is complete. You can now open Internet Explorer and navigate to the CMS application web site.
