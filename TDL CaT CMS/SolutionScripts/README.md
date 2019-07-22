# SolutionScripts

This folder contains PowerShell scripts / modules for developers to use when working with the NATO CMS.

## Requirements

- The [SQL Server PowerShell Module](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-ps-module).
    > After installing the module you may need to restart Visual Studio and/or your computer for the module to be correctly detected.
- The [PowerShell Tools for Visual Studio](https://marketplace.visualstudio.com/items?itemName=AdamRDriscoll.PowerShellToolsforVisualStudio2017-18561) extension.

## Usage

To use the cmdlets provided by these scripts a configuration file is required. Copy the file 'Private.ScriptConfiguration.xml.sample' to 'Private.ScriptConfiguration.xml' within the 'SolutionScripts' folder and fill out the following values:

- `TargetDatabaseName` set to `NAT001_{YOUR INITIALS HERE}_DEV`, replacing {YOUR INITIALS HERE} with your initials (e.g. NAT001_BN_DEV)
- `TargetDatabaseDataFile` set to `C:\Program Files\Microsoft SQL Server\MSSQL13.MSSQLSERVER\MSSQL\DATA\NAT001_{YOUR INITIALS HERE}_DEV.mdf`, replacing {YOUR INITIALS HERE} with your initials (e.g. C:\Program Files\Microsoft SQL Server\MSSQL13.MSSQLSERVER\MSSQL\DATA\NAT001_BN_DEV.mdf)
- `TargetDatabaseLogFile` set to `C:\Program Files\Microsoft SQL Server\MSSQL13.MSSQLSERVER\MSSQL\DATA\NAT001_{YOUR INITIALS HERE}_DEV_Log.ldf`, replacing {YOUR INITIALS HERE} with your initials (e.g. C:\Program Files\Microsoft SQL Server\MSSQL13.MSSQLSERVER\MSSQL\DATA\NAT001_BN_DEV_Log.ldf)

To load the cmdlets provided in this folder:

1. In Visual Studio open a `PowerShell Interactive Window`.
1. Use `cd` to change to the `SolutionScripts` directory.
1. Run `Import-Module .\Nato.Cms.PowerShell.psm1`.
