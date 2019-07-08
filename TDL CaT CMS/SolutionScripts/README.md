# SolutionScripts

This folder contains PowerShell scripts / modules for developers to use when working with the NATO CMS.

## Requirements

- The [SQL Server PowerShell Module](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-ps-module).
    > After installing the module you may need to restart Visual Studio and/or your computer for the module to be correctly detected.
- The [PowerShell Tools for Visual Studio](https://marketplace.visualstudio.com/items?itemName=AdamRDriscoll.PowerShellToolsforVisualStudio2017-18561) extension.

## Usage

To use the cmdlets provided by these scripts a configuration file is required. The file must be stored in the `SolutionScripts` folder and be named `Private.ScriptConfiguration.xml`. A sample file is provided called `Private.ScriptConfiguration.xml`.

To load the cmdlets provided in this folder:

1. In Visual Studio open a `PowerShell Interactive Window`.
1. Use `cd` to change to the `SolutionScripts` directory.
1. Run `Import-Module .\Nato.Cms.PowerShell.psm1`.
