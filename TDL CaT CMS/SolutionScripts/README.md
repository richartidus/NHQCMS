# SolutionScripts

PowerShell modules and scripts in this directory are automatically loaded into Visual Studio's Package Manager Console.

The [SQL Server PowerShell Module](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-ps-module) is required
to use cmdlets that interact with SQL databases.
Recent versions of the SQL module are only provided in 64-bit, causing issues with the Package Manager Console, which
only runs in 32-bit. A workaround for this is to install PowerShell Tools for Visual Studio via the Visual Studio
Installer. Then open a PowerShell Interactive Window in Visual Studio, cd to this folder and run
`Import-Module .\Nato.Cms.PowerShell.psm1`.

To use the cmdlets provided by these scripts a configuration file is required. The file must be stored in the
`SolutionScripts` folder and be named `Private.ScriptConfiguration.xml`. A sample file is provided called
`Private.ScriptConfiguration.xml`.

The [SolutionScripts](https://github.com/mhinze/solutionscripts) NuGet package installed in `Nato.Cms.Common`
automatically scans and loads PowerShell files from this directory. The name of this folder / project should not be
changed or moved, as the package expects to find it at `SolutionScripts`.

When working on PowerShell scripts that are automatically loaded you can use the `Update-SolutionScripts` cmdlet to
re-load the scripts without restarting Visual Studio.

See [the README on GitHub](https://github.com/mhinze/solutionscripts#how) for further details on how the package loads
scripts.
