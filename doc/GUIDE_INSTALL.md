# NATO - CMS: Install Guide

## Introduction
This document contains instructions on how to install/upgrade the NHQC3S CMS application, referred to as the CMS here on in, on to the NATO server infrastructure.

## Dependencies
### Server Applications
The following server applications are required to install the CMS:
- Microsoft SharePoint Server 2013 instance
  - March 2015 Cumulative Update (build 15.0.4701.1001) or later to be installed.
  - Extranet Collaboration Manager license for configuration later in the deployment procedure.
- Microsoft IIS instance (v8.0 or higher)
- Microsoft SQL Server database instance (2012 or higher)
- SMTP server

All Microsoft applications must be running on Windows Server 2012 R2 Standard or higher.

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
The following should be carried out in the order as layed out in this document.

We recommend that you perform a full backup of all server instances before continuing with the installation of the CMS.

**NOTE: If you have already installed the CMS application and want to perform an upgrade, please use the 'Upgrade Instructions' section instead.**

### Create Active Directory account
An active directory account is required to run the CMS. This account will be used to run the application pool on the IIS server and gain access to the database instance.

- Create an Active Directory account for the CMS. This account does not need any additional permissions at this time.

### Install the 'NATO CMS SharePoint Integration' package
The 'NATO CMS SharePoint Integration' package provides the resources required by the CMS, including document, list and site templates:

1. Log in to the SharePoint 2013 server via Remote Desktop. An account with administrative permissions on the SharePoint farm must be used.

2. Copy the 'CMS Installer Package' onto the server and extract it.

3. Open the 'SharePoint 2013 Management Shell' and navigate to the 'CMS Installer for SharePoint' folder within the extracted 'CMS Installer Package'.

4. Run the following command to install the 'NATO CMS SharePoint Integration': ```.\UpdateSolution.ps1```

5. Check that the installation was successfully deployed by logging into the SharePoint 2013 Central Administration and navigating to the System Settings -> NATO CMS SharePoint Integration -> View CMS SharePoint Integration Versions

### Setup the SharePoint Web Application and Site Collection
The CMS requires a SharePoint Web Application to be created and to have the Extranet Collaboration Manager (ExCM) software configured on it.

In SharePoint 2013 Central Administration create a new Web Application and configure ExCM on it. Instructions on how to do this can be found at the ExCM website: http://excm2013.helpdocsonline.com/excm-2013-installation-guide, however some steps require additional actions, as listed below:

  - STEP 1, ACTION 8: When setting the properties of the new Web Application the "Word Automation Services" connection must be enabled. This can be verified and set in the "Service Application Connections" section of the web application properties, as shown below.
 
  - STEP 2, ACTION 4: When creating the site collection use the Team Site template.

  - STEP 9, ACTION 4 - 6: A system account also needs to be created in addition to the Administrator account. Make a note of the username of this account for use later in the deployment process.

  - STEP 9, ACTION 8: Ensure that the system account created in the step above is also added as a site collection administrator.

Once the Web Application has been created, perform the following steps:

1. Log in to SharePoint 2013 Central Administration and navigate to the Application Management -> Manage Web Applications screen.

2. Select the Web Application created for the CMS.

3. Select the drop-down on the General Settings button and select Resource Throttling.

4. Change the List View Threshold to 30000000.

5. Click OK.

### Create the SharePoint NHQC3S top-level site
The CMS requires a top-level site to be created for the NHQC3S using the 'NATO CMS Top-Level Site' template:

1. Navigate to the SharePoint team site created previously. Log in using an account with administrative privileges.

2. Navigate to the 'Site Settings', then to 'Site collection features'. Ensure the "NATO CMS SharePoint Site Integration" and "NATO CMS SharePoint DGWM Integration" features are active. If not, activate them.

3. Navigate to Site Contents and then click 'new subsite'.

4. Create a new site with:
    - Title set to 'NHQC3S'
    - URL name set to 'NHQC3S'
    - Template Selection set to 'NATO CMS Top-Level Site', under the 'NATO CMS' section.
    - Leave the rest of the settings and click "Create".

### Setup the CMS database permisisons for Extranet Collaboration Manager
The active directory account created for the CMS needs to be given permission to access the Extranet Collaboration Manager database:

1. Log in to the SQL server hosting the Extranet Directory database using SQL Management Studio.

2. Navigate to Security -> Users within the Extranet Directory database. Right-click the Users folder and select 'New User...'

3. In the dialog select "Windows user" as the User type.

4. Enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) into the user name and login name.

5. On the Membership page of the dialog ensure the user has all of the roles that begin with "aspnet_".
 
6. Click OK.

### Create the CMS database
The CMS requires a SQL database instance to be created:

1. Log in to the SQL server that will be hosting the CMS database using SQL Management Studio.

2. In Management Studio right-click databases and select "New Database…"

3. The database can be created with any name. In this documentation the name "CMS" will be used.

4. No other setting need to be changed. Click OK to create the database.

5. Navigate to Security -> Users within the created CMS database. Right-click the Users folder and select 'New User...'

6. In the dialog select "Windows user" as the User type.

7. Enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) into the user name and login name.

8. On the Membership page of the dialog ensure the user has the following roles:
    - db_datareader
    - db_datawriter
    - db_ddladmin
 
9. Click OK.

### Setup the IIS server
The CMS requires an IIS server to be configured:

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

2. Open the Server Manager and start the Add Roles and Features Wizard

3. On the Server Roles page add the 'Web Server (IIS)' roles and ensure the following sub-roles are ticked:
    - Web Server
      - Application Development
        - .NET Extensibility 4.5
        - ASP.NET 4.5
        - ISAPI Extensions
        - ISAPI Filters
    - Management Tools
 
4. On the Features page ensure that the the following features are ticked:
    - .NET Framework 4.5 Features
      - ASP.NET 4.5
 
5. Complete the Add Role wizard.

6. Right-click the Start button, click 'Run', enter 'lusrmgr.msc' and click OK.

7. Navigate to the Groups folder, double-click the IIS_IUSRS group, and click "Add…"

8. Enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) and click OK.

9. Click OK on the group properties dialog and then close the Local Users and Groups management console.

10. Install the Microsoft Web Deploy extension: http://www.iis.net/downloads/microsoft/web-deploy

11. Open the IIS Manager and remove any default sites from IIS.

12. Create the site for the CMS by right-clicking the 'Sites' folder and select 'Add website…'. The site name must be set to 'CMS App Web'. The application pool should also be left as CMS App Web. Ensure that the "Start Website immediately" checkbox is unselected. Any other settings can be set to your required options (however enabling HTTPS/SSL is strongly recommended). Click OK.

13. Go to the Application Pools page, right-click the CMS App Web pool and select 'Advanced Settings…', find the Identity property and select it. Then click the button on the right to open the Application Pool Identity dialog, select "Custom account" and then click the "Set…" button. In the User name box enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) and the password, then click OK.

14. Click OK on the Application Pool Identity and Advanced Settings dialogs.

15. Right-click the CMS App Web pool and select 'Stop' (if available), then 'Recycle…', then 'Start'.

16. Go to the Sites page and select the CMS App Web site. In the actions side bar click 'Stop' (if available), then 'Start'.

17. Ensure that the IIS server trusts the SharePoint servers SSL certificate (if using HTTPS) by opening Internet Explorer and navigate to the SharePoint Team Site created previously. Ensure that no certificate warnings were shown when navigating to the site. If there was a certificate warning the server must be configured to trust the certificate used by the SharePoint site.

### Install the 'Nato.Cms.App.Web.deploy' package
The 'Nato.Cms.App.Web.deploy' package provides the ASP.NET application required by the CMS.

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

2. Copy the 'CMS Installer Package' onto the server and extract it.

3. Open the 'Command Prompt' and navigate to the 'CMS Installer for IIS' folder within the extracted 'CMS Installer Package'.

4. Run the following command to install the 'Nato.Cms.App.Web.deploy': ```Nato.Cms.App.Web.deploy.cmd /y```

5. Open the IIS Manager, then 'Sites' and the right click on the 'CMS App Web' and click 'Explore'

6. Rename the 'Private.ConnectionStrings.config.sample' to 'Private.ConnectionStrings.config'. Then open the file in a text editor and modify the following values:
    - ```CMS_DB_SERVER``` The server name of the SQL server hosting the CMS database instance
    - ```CMS_DB_NAME``` The name of the CMS database instance
    - ```EXTRANET_DB_SERVER``` The server name of the SQL server hosting the Extranet Collaboration Manager database instance

7. Rename the 'Private.AppSettings.config.sample' to 'Private.AppSettings.config'. Then open the file in a text editor and modify the following values:
    - ```SHAREPOINT_NHQC3S_URL``` The URL to the SharePoint site collection created previous, with '/NHQC3S' appened to the end. For example if the team site was created at the address: https://example.borwell.com, the value in this field would need to be https://example.borwell.com/NHQC3S/
    - ```CMS_System_ACCOUNT_USERNAME``` The username of the account created during the ExCM setup
    - ```CMS_System_ACCOUNT_PASSWORD``` The password of the account created during the ExCM setup
    - ```LOG_FOLDER``` The folder which fill contain a log file should the database logging fail.  This must not include the trailing slash (e.g. C:\Logs\NCMS)
    - ```SMTP_SERVER_NAME``` The address of the SMTP server to be used to send system emails
    - ```MAIL_NO_REPLY_ADDRESS``` The email address that will be used to send system emails from (e.g. noreply@borwell.com)

8. Open the 'Command Prompt' and navigate to 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'

9. Run the following command to grant the active directory account created for the CMS access to the web.config encyrption key (replace DOMAIN\CMS_Account with the actual full domain name of the active directory account):

    ```aspnet_regiis –pa "NetFrameworkConfigurationKey" "DOMAIN\CMS_Account"```

10. Run the following command to encrypt the connectionStrings section of the web.config file:

    ```aspnet_regiis -pe "connectionStrings" -site "CMS App Web" -app "/"```

11. Run the following command to encrypt the appSettings section of the web.config file:

    ```aspnet_regiis -pe "appSettings" -site "CMS App Web" -app "/"```

12. Run the following command to restart the IIS site:

    ```iisreset ```

13. Remove the 'Private.AppSettings.config' file, as the content of this file is encrypted into the 'Web.config' file.

14. Open Internet Explorer and navigate to the CMS App Web site (http://localhost). At the log in screen click 'Request Access', which may take some time initally as the database instance of the CMS is initilaised. Then close Internet Explorer.

### Migrate the DLWG databases
The CMS requires the exisiting DLWG databases to migrated into the CMS database instance:

1. Log in to the SQL server that will be hosting the CMS database using SQL Management Studio.

2. In Management Studio right-click databases and select "Restore Database…"

3. Restore the DLWGCMDB and DLWGVoting database backups provide by DLSS.

4. Click 'Open File', navigate to the 'CMS Migration Tooling' -> 'SQL Scripts' folder within the extracted 'CMS Installer Package' and select all of the .sql files to open.

5. Select the '1 InstallationAndMigrationScript.sql' script and execute it.

6. Select the '2 NTDLIPMigrationScript.sql' script and execute it.
 
7. Select the '3 DGWMUpdateScript.sql' script and execute it.

8. Verify the data has migrated by opening the CMS database and viewing data in the Document table.

9. If successful the DLWGCMDB and DLWGVoting databases can be dropped and removed.

### Migrate the DLWG documents
The CMS requires the exisiting DLWG documents to migrated into the CMS SharePoint instance:

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

2. Open Explorer and navigate to the 'CMS Migration Tooling' -> 'Document Migration Tool' folder within the extracted 'CMS Installer Package'.

3. Rename the 'Private.ConnectionStrings.config.sample' to 'Private.ConnectionStrings.config'. Then open the file in a text editor and modify the following values:
    - ```CMS_DB_SERVER``` The server name of the SQL server hosting the CMS database instance
    - ```CMS_DB_NAME``` The name of the CMS database instance
    - ```EXTRANET_DB_SERVER``` The server name of the SQL server hosting the Extranet Collaboration Manager database instance

4. Rename the 'Private.AppSettings.config.sample' to 'Private.AppSettings.config. Then open the file in a text editor and modify the following values:
    - ```SHAREPOINT_NHQC3S_URL``` The URL to the SharePoint site collection created previous, with '/NHQC3S' appened to the end. For example if the team site was created at the address: https://example.borwell.com, the value in this field would need to be https://example.borwell.com/NHQC3S/
    - ```CMS_System_ACCOUNT_USERNAME``` The username of the account created during the ExCM setup
    - ```CMS_System_ACCOUNT_PASSWORD``` The password of the account created during the ExCM setup
    - ```Documents_Root_Folder``` The folder containing the documents from the CMDB to migrate (can be left as a blank string if there are no documents to migrate).
    - ```INITIAL_USER_NAME``` The username (email address) that will be used to create the initial user account for the CMS.
    - ```INITIAL_USER_PASSWORD``` The password that will be used for the initial user account for the CMS.

5. Run DocumentMigrationTool.exe. The tool will configure the required SharePoint sites, migrate the documents and create an initial user account. Type 'M' to start the migration and type 'Y' to confirm.

### Create Schedule Task
The CMS requires a scheduled task to be created that ensures that elapsed collaborations on a document are returned back to their Draft state:

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used

2. Right click the Start button, click 'Run', enter 'Taskschd.msc' and click OK

3. On the right hand side of the task scheduler, click 'Create Task…'
    - General
      - Name set to 'NATO CMS End Elapsed Collaborations'
      - Security options
        - Click 'Change User or Group'
          - Enter the full domain name of the active directory account (e.g. DOMAIN\CMS_Account) into the user name and login name.
        - Select 'Run whether user is logged on or not'.
          - Tick 'Do not store password'
    - Triggers
      - Click 'New...'
        - Begin the task set to 'On a schedule'
        - Settings
          - Select 'Daily'
          - Start set to tomorrows date with time set to midnight (12:00:00 AM or 00:00:00)
          - Untick 'Synchronize across time zones'
          - Recur every set to '1' day
        - Advance settings
          - 'Stop task if it runs longer than' set to '1 hour'
          - Tick 'Enabled'
    - Actions
      - Click 'New...'
        - Action set to 'Start a program'
        - Settings
          - Program/script set to "C:\Program Files\Internet Explorer\iexplore.exe" (including the quotation marks)
          - 'Add arguments' set to '{ServerName}/Collaboration/EndElapsedCollaborations'
    - Settings
      - Tick 'Run task as soon as possible after a scheduled start is missed'
      - Tick 'If the task fails, restart every'
        - Time set to '1 minute'
      - 'Attempt to restart up to' set to '3' times
      - 'Stop the task if it runs longer than' and set the time to '1 hour'
      - 'If the task is already running, then the following rule applies' set to 'Stop the existing instance'

4. Close Task Scheduler.

### Final steps
The CMS installation is complete. You can now open Internet Explorer and navigate to the CMS application web site. The initial account created by the Document Migration Tool can be used to log into the system.

## Upgrade Instructions
The following should be carried out in the order as layed out in this document.

We recommend that you perform a full backup of all server instances before continuing with the upgrade of the CMS.

### Upgrade the 'NATO CMS SharePoint Integration' package
The 'NATO CMS SharePoint Integration' package provides the resources required by the CMS, including document, list and site templates:

1. Log in to the SharePoint 2013 server via Remote Desktop. An account with administrative permissions on the SharePoint farm must be used.

2. Copy the 'CMS Installer Package' onto the server and extract it.

3. Open the 'SharePoint 2013 Management Shell' and navigate to the 'CMS Installer for SharePoint' folder within the extracted 'CMS Installer Package'.

4. Run the following command to install the 'NATO CMS SharePoint Integration': ```.\UpdateSolution.ps1```

5. Check that the upgrade was successfully deployed by logging into the SharePoint 2013 Central Administration and navigating to the System Settings -> Farm Management -> Manage farm solutions.

### Upgrade the 'Nato.Cms.App.Web.deploy' package
The 'Nato.Cms.App.Web.deploy' package provides the ASP.NET application required by the CMS.

1. Log in to the IIS server via Remote Desktop. An account with administrative permissions on the IIS server must be used.

2. Copy the 'CMS Installer Package' onto the server and extract it.

3. Open the 'Command Prompt' and navigate to the 'CMS Installer for IIS' folder within the extracted 'CMS Installer Package'.

4. Run the following command to upgrade the 'Nato.Cms.App.Web.deploy': ```Nato.Cms.App.Web.deploy.cmd /y```

5. Open the IIS Manager, then 'Sites' and the right click on the 'CMS App Web' and click 'Explore'

6. Rename the 'Private.AppSettings.config.sample' to 'Private.AppSettings.config'. Then open the file in a text editor and modify the following values:
    - ```SHAREPOINT_NHQC3S_URL``` The URL to the SharePoint site collection created previous, with '/NHQC3S' appened to the end. For example if the team site was created at the address: https://example.borwell.com, the value in this field would need to be https://example.borwell.com/NHQC3S/
    - ```CMS_System_ACCOUNT_USERNAME``` The username of the account created during the ExCM setup
    - ```CMS_System_ACCOUNT_PASSWORD``` The password of the account created during the ExCM setup
    - ```LOG_FOLDER``` The folder which fill contain a log file should the database logging fail.  This must not include the trailing slash (e.g. C:\Logs\NCMS)
    - ```SMTP_SERVER_NAME``` The address of the SMTP server to be used to send system emails
    - ```MAIL_NO_REPLY_ADDRESS``` The email address that will be used to send system emails from (e.g. noreply@borwell.com)

7. Open the 'Command Prompt' and navigate to 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'

8. Run the following command to encrypt the appSettings section of the web.config file:

    ```aspnet_regiis -pe "appSettings" -site "CMS App Web" -app "/"```

9. Run the following command to restart the IIS site:

    ```iisreset ```

10. Remove the 'Private.AppSettings.config' file, as the content of this file is encrypted into the 'Web.config' file.

11. Check that the upgrade was successfully deployed by logging into the CMS App Web site.

### Final steps
The CMS upgrade is complete. You can now open Internet Explorer and navigate to the CMS application web site.