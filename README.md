# NATO - CMS

The NATO Content Management System (CMS) is an ASP.NET MVC web application that utilises SharePoint 2016 infrastructure to provide version control for the documentation supporting Configuration Items, such as Change Proposals with Comment Sheets, Information Papers and Working Papers. The CMS provides defined workflows to generate these documents and allows NATO members to manage these documents through meetings and voting workflows.

## Development Environment

The following tooling/applications are required to build, run and test the project:

- &gt;= Visual Studio 2017 with C# 6.0, .NET Framework 4.8 with ASP.NET and IIS Express
- [Papercut](https://github.com/ChangemakerStudios/Papercut)
- &gt;= SQL Server Express 2017
- SharePoint 2016 (Provided by `sp16-nat001-dev` which is hosted on-premises)

### NuGet Configuration

To restore the correct packages the NuGet configuration in the development environment must use the [NATOFeed](https://pkgs.dev.azure.com/borwell/9ed2c12e-0bfb-4dc6-bc0e-601980efbec7/_packaging/NATOFeed/nuget/v3/index.json) feed.
This is due to Microsoft's Open XML SDK not being hosted on the normal NuGet package source. See the [GitHub repository](https://github.com/OfficeDev/Open-Xml-Sdk#how-to-install-the-nuget-package) for more details.
The azure feed has been configured to prioritise the correct feed for the Open XML SDK package.

To add the azure feed configuration the Visual Studio:

- Open tools -> NuGet Package Manager -> Package Manager Settings
- Change view to "Package Sources".
- Click the green `+` icon to add a new package source.
- The `source` URL should be `https://pkgs.dev.azure.com/borwell/9ed2c12e-0bfb-4dc6-bc0e-601980efbec7/_packaging/NATOFeed/nuget/v3/index.json`
- The name should be set to `NATOFeed`.
- Press update, ensuring the values are reflected in the source list above.
- Above the list, press the `UP` arrow to move the NATO Feed` source to the top.

### Configuration files

Before you can build/test/run the project, you will need to configure the following files:

- Copy the file 'Private.AppSettings.config.sample' to 'Private.AppSettings.config' within the 'Nato.Cms.App.Web' project and fill out the following values:
  - `ROOT_URL` set to `https://localhost:44300`
  - `SHAREPOINT_NHQC3S_URL` set to `http://sp16-nat001-dev/NHQC3S`
  - `CMS_System_ACCOUNT_USERNAME` set to `cms@nato.systems.ltd`
  - `CMS_System_ACCOUNT_PASSWORD` set to `B0rw3ll!`
  - `LOG_FOLDER` set to `C:\Logs`
  - `SMTP_SERVER_NAME` set to `localhost`
  - `MAIL_NO_REPLY_ADDRESS` set to `noreply@dev.nato.systems.ltd`

- Copy the file 'Private.ConnectionStrings.config.sample' to 'Private.ConnectionStrings.config' within the 'Nato.Cms.App.Web' project and fill out the following values:
  - `CMS_DB_SERVER` set to `(localdb)\MSSQLLocalDB`
  - `CMS_DB_NAME` set to `NAT001_XX_DEV` (where `XX` is your initials)
  - `EXTRANET_DB_SERVER` set to `sp16-nat001-dev`
  - In the `ExtranetDirectory` connection string replace `Integrated Security=True` with `User Id=sa; Password=B0rw3ll!;`

### Solution Scripts

To use the PowerShell cmdlets provided by the `SolutionScripts` project see `TDL CaT CMS\SolutionScripts\README.md`.

### Database Restoration

Before running the CMS for the first time in development a database backup needs to be restored to the database configured in the 'Private.ConnectionStrings.config' file. This can be accomplished by using the `Restore-Database` PowerShell cmdlet. See the Solution Scripts section above for details on how to load the cmdlet.

If for any reason the Powershell cmdlet fails you can also restore a database by:

Downloading NAT001_DEV.bak file from NATO -> Files -> Dev folder

Move .bak file to C://Temp folder

Restore backup in MSSMS

Rename NAT001_DEV to NAT001_XX_DEV (where XX is your initials)

### How to update database backups

When the customer provides new database backups steps need to be followed to ensure all environments use the updated backup. Steps can be found in the `doc\NEW_DATABASE_BACKUP_RESTORE_PROCEDURE.md` file.

### How to build

#### Web Application and Tooling

The project's Web Application and Tooling can be built using Visual Studio's built-in tooling.

#### CI Build Slave Requirements

During CI builds the solutions are built on the `CI-SP2016-WIN2016-64` slave hosted at `vmware.borwell.com`. If the build slave is unavailable then requirements for a new slave are below.

The build slave being used to build the project requires the following software to be installed:

- Git
- NuGet
    > `nuget.exe` must be available on the system `PATH`
    > NuGet must be configured to use the borwell NuGet feed on `nexus.borwell.com`
- Node.js
    > `npm` must be available on the system `PATH`
- dotnet-sonarscanner dotnet tool
    > Install by running `dotnet tool install dotnet-sonarscanner --global`
- Visual Studio 2019 Build Tools
    > The `Web development build tools` and `Office / SharePoint build tools` workloads must be installed.
- Visual Studio Test Agent 2019
- .NET Framework 4.8 Developer Pack
- SharePoint 2016 Pre-requisites
- SharePoint 2016 Standard
    > SharePoint just needs to be installed via the `setup.exe`. After completing the `setup.exe` wizard farm configuration is not required.

**IMPORTANT**
The project has been moved from Jenkins onto Azure DevOps and at this point (1/11/2021) the build pipelines are still under construction. There is a goal to eventually host the development and staging servers in Azure but as yet, this is not implemented and as a result, the build pipeline does not implement CI/CD but terminates at the point of building the deployment artifacts.
N.B. The build pipeline is now fully operational.

The Sharepoint build agent is now hosted at [Microsoft Azure: BuildAgentVM](https://portal.azure.com/#@borwell.com/resource/subscriptions/56a239e1-0ebf-4e07-9efc-4abdba36a491/resourceGroups/Sharepoint2016BuildAgentRG/providers/Microsoft.Compute/virtualMachines/BuildAgentVM/overview) / [
Azure Dev Ops: SharePointAgent](https://dev.azure.com/borwell/NATO%20CMS/_settings/agentqueues?queueId=457&view=agents). In order to minimise costs, the agent should be stopped when not in use.

The `Nato.Cms.SharePointIntegration.Common` project requires Visual Studio environment variables to be available during build to determine the location of some of the required SharePoint DLLs. These environment variables are not available during Jenkins CI builds, and must be manually configured to be system environment variables:

1. On the build slave run the `Developer Command Prompt for VS 2019`.
1. Run the `set` command.
1. Find the `DevEnvDir` environment variable. This variable needs to be created as a system environment variable with the same value as shown from the `set` command.

#### SharePoint Solution

The `CmsSharePointIntegration` project requires SharePoint 2016 to be installed locally on the development machine. As this is a major resource hog and changes the Windows system, a virtual machine should be created at `vmware.borwell.com` with SharePoint 2016 and Visual Studio installed on it.

### How to test

#### Unit Testing

The project utilises the Unit Test Framework provided by .NET Framework. Visual Studio provides built-in tooling to run these unit tests within the developer's local environment.

#### Factory Acceptance Testing (FAT)

Details on how to perform the FAT are described in `doc/TEST_ACCEPTANCE.md`.

The testing environment hosted on `SP16-NAT001-STG` provides a replicated environment of the customer's production environment. It has been initialised with an actual dataset provided by the customer, which allows them to evaluate new releases of the project before it is installed in their own production environment.

Details on how to deploy a release of the project are described in the `How to deploy to staging` section.

The testing environment can be accessed internally at:

- [https://NATO-Share-Dev:4434/nato/cms](https://NATO-Share-Stg:4434/nato/cms)

### How to run

The project can be run locally using Visual Studio's built-in tooling.

The master environment hosted on `NATO-Share-Dev` is automatically updated by Jenkins CI with the latest version of the project that is available in the `master` branch.

The master environment can be accessed at:

- Internal: [https://sp16-nat001-dev:4434/nato/cms](https://sp16-nat001-dev:4434/nato/cms)
- External: [https://customers-dev.borwell.com/nato/cms](https://customers-dev.borwell.com/nato/cms)

### How to install

Details on how to install the project are described in `doc/GUIDE_INSTALL.md`

## Staging Environment

The staging environment hosted on `SP16-NAT001-STG` provides a replicated environment of the customer's production environment. It has been initialised with an actual dataset provided by the customer, which allows them to evaluate new releases of the project before it is installed in their own production environment.

The staging environment can be accessed at:

- Internal: [https://sp16-nat001-stg:4434/nato/cms](https://sp16-nat001-stg:4434/nato/cms)
- External: [https://customers.borwell.com/nato/cms](https://customers.borwell.com/nato/cms)

### How to deploy to staging

The Virtual Machine `SP16-NAT001-STG` hosted on `WATCHKEEPER` hosts the staging environment for this project.

Before we deploy to the staging environment, we need to create a new release of the project to deploy. Release building is an automated process performed by the Jenkins CI job.

Before generating a release, log into `vmware.borwell.com` and create a snapshot of the current state of `SP16-NAT001-STG` (label the snapshot `BEFORE-vX.Y.Z` where `X.Y.Z` is the release version that you are about to deploy).

To create a release branch, first ensure that you have updated to the branch that you want to create a release from (usually from the `master` branch), have pulled any changes and have no files locally to commit and/or push. Then navigate to the `Tools` folder, open a PowerShell prompt and run the following command:

`.\CreateRelease.ps1 -MajorVersion X -MinorVersion Y -PatchVersion Z`

This script will create a release branch named `release\X.Y.Z` and commit the required file changes to update the version number in the software package. Review the changes made and if you are happy with them, push them to the remote repository. This will trigger the Jenkins CI job to build, which at the end of the process will ask if you want to deploy it to the staging server. By telling the job to proceed, the release will be published to the staging server.

Once the deployment is complete, create a snapshot of the new system state (label the snapshot `AFTER-vX.Y.Z` where `X.Y.Z` is the release version that you have deployed).

Once a release has been made public, we recommend that you create a pull request to merge the release branch into `master` and tag the commit with the version number.

### How to perform a customer demonstration

Customers can access the staging environment by using the follow external web address:

- [https://customers.borwell.com/nato/cms](hhttps://customers.borwell.com/nato/cms)

They will need to use their borwell Intranet credentials to login through our external firewall before they can access staging environment.

## Useful Links

### Project links

- [SharePoint: Project Site](https://borwellltd.sharepoint.com/sites/Project-NATO)
- [Azure DevOps: Project Overview](https://dev.azure.com/borwell/NATO%20CMS)
- [Azure DevOps: Build Pipelines](https://dev.azure.com/borwell/NATO%20CMS/_build)

### Developer links

- [Software Development Guides](https://borwellltd.sharepoint.com/sites/BMS/Software%20Guides/)
