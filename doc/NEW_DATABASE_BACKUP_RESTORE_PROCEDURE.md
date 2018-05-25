# New Database Backup Restore Procedure

When a new database backup is received from NATO the following steps must be performed to enable use in development.

## Add database backup file to file share

When a developer uses the `Restore-Database` cmdlet the database backup is retrieved from a file share on the `\\DEV-MSSQL` server. To ensure all developers are using the same backup the following steps must be followed.

### Retrieve backup from SharePoint

1. Database backups provided by NATO are usually uploaded to the NATO CMS customer site: https://share.borwell.com/customers/nato/cms/Documents/Forms/AllItems.aspx?RootFolder=%2Fcustomers%2Fnato%2Fcms%2FDocuments%2FBackups&FolderCTID=0x01200099C7A405439E7C4EA7F1F245CC896CA8&View=%7B74282AB0-F814-4A33-B6AC-71E7955C4F1E%7D
    - The uploaded backup ZIP should renamed to have a name in the format `CMS YYYY_MM_DD.zip` (where `YYYY_MM_DD` is the date of the database backup).
    - Once renamed a major version of the backup should be published and then approved.
1. Download and extract the database backup.

### Restore backup to file shares

1. Navigate to the database backup file share: `\\DEV-MSSQL\MSSQL Backups\NAT001`.
1. Create a new folder with the name in the format `YYYY-MM-DD` (where `YYYY-MM-DD` is the date of the database backup). Copy the `CMS.bak` file into the created folder.
1. If this is the latest backup provided by NATO you will also need to copy the `CMS.bak` file to the latest folder. Navigate back to database backup file share and open the `latest` folder. Copy the backup, overwriting any existing `CMS.bak` file in the folder.
1. Repeat the above steps for the remaining file shares below (if credentials are requested use username `.\Administrator` and the standard borwell password):
    - `\\SP-NAT001-DEV\MSSQL Backups\NAT001`
    - `\\SP-NAT001-STAGE\MSSQL Backups\NAT001`

## Restore database backup to master & staging

The following steps show how to restore the database backup to the master and staging instances of the CMS.

### Snapshot master and staging VMs

1. Navigate to `https://esxi-nato/` and log in (use username `root` and standard borwell password). If an error message is shown when logging in reload the page and click the `Log in` button instead of using the return key.
1. Create a snapshot on both the `SP-NAT001-DEV` and `SP-NAT001-STAGE` VMs.

### Restore CMS database

1. Open `SQL Server Management Studio` and connect to the database on `SP-NAT001-DEV` using username `sa` and the standard borwell password.
1. Delete the `CMS` database.
1. Restore the latest `CMS` database from the file share (`C:\Program Files\Microsoft SQL Server\MSSQL12.MSSQLSERVER\MSSQL\Backup\NAT001\latest\CMS.bak`).
1. Repeat the above steps for the database on `SP-NAT001-STAGE`.

## Sync Extranet Users

New database backups may contain new users that are not in our `ExtranetDirectory` database on `DEV-MSSQL`. The following steps ensure that all users in the database backup can be used for logging in.

> These steps only need to be performed on the master and staging databases (development databases have development users added when using the `Restore-Database` cmdlet).
>
> Ensure the database backup has been restored by following the steps above.
>
> LinqPad is required to run the script to sync Extranet users.

### LinqPad Script Configuration

1. In the CMS git repository check out the version of the CMS that the database backup was taken from.
1. Open the CMS and perform a rebuild of the solution.
1. Download the LinqPad script from BitBucket: https://code.borwell.com/snippets/ffc4752e8cd545759f636c1a1914fe96
1. Open the LinqPad script and press F4 to open Query Properties.
1. On the `Additional References` tab click `Add...` then `Browse`. Select all of the .dll files in the repositories `TDL CaT CMS\Nato.Cms.App.Web\bin` folder and click `Open`.
1. Click OK to close the properties window. Press CTRL+S to save your changes.

### Run LinqPad Script

> Ensure you have configured the script by performing the above steps.

1. Press F4 to open the Query Properties. Navigate to the `App.config` tab.
1. Ensure the data source for the `CmsContext` connection string is set to `SP-NAT001-DEV`.
1. Ensure the `SharePointUrl` setting is set to `http://sp-nat001-dev/sites/cvs/nhqc3s`.
1. Click OK.
1. Press F5 to run the script. When it finished the users are synced.
1. Repeat the above steps for the staging server. The `CmsContext` connection string will need to be set to `SP-NAT001-STAGE` and the `SharePointUrl` to `http://sp-nat001-stage/NHQC3S`.

## Finishing Up

1. Notify the customer that the staging server has been updated with the latest backup.
1. Notify developers there is a new database backup and that the `Restore-Database` cmdlet needs to be run to use it.
