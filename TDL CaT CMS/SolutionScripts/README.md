# SolutionScripts

PowerShell modules and scripts in this directory are automatically loaded into Visual Studio's Package Manager Console.

The [SolutionScripts](https://github.com/mhinze/solutionscripts) NuGet package installed in `Nato.Cms.Common`
automatically scans and loads PowerShell files from this directory. The name of this folder / project should not be
changed or moved, as the package expects to find it at `SolutionScripts`.

When working on PowerShell scripts that are automatically loaded you can use the `Update-SolutionScripts` cmdlet to
re-load the scripts without restarting Visual Studio.

See [the README on GitHub](https://github.com/mhinze/solutionscripts#how) for further details on how the package loads
scripts.
