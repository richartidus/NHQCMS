using System;
using Microsoft.SharePoint.Client;
using System.IO;

namespace DocumentMigrationTool
{
    static class Program
    {
        static void Main()
        {
            try
            {
                Console.WriteLine("NATO Document Migration Tool for CMS v{0}", typeof(Nato.Cms.App.Web.BundleConfig).Assembly.GetName().Version);
                Console.WriteLine("Using configuration file '{0}'.", Path.GetFileName(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile));
                Console.WriteLine();

                Output.Initialise();
                Repositories.Initialise();

                SharePoint.Initialise();
                SharePoint.VerifySite();

                SharePointSites.CreateSites();

                Documents.MigrateAll();

                UserCreator.CreateInitialUser();

                ConsoleHelpers.WriteTitle("Finishing");
                Output.Write("Closing connections... ");
                SharePoint.Dispose();
                ConsoleHelpers.WriteSuccessString("Done");

                ConsoleHelpers.WriteTitle("Finished");
                ConsoleHelpers.WriteSuccessString("Migration completed successfully.");
            }
            catch (ServerException spException)
            {
                ConsoleHelpers.SetErrorColours();

                Output.WriteLine(spException.Message);
                Output.WriteLine(spException.StackTrace);

                Output.WriteLine("HRESULT: {0}", spException.HResult);
                Output.WriteLine("Server error code: {0}", spException.ServerErrorCode);
                Output.WriteLine("Server error details: {0}", spException.ServerErrorDetails ?? "N/A");
                Output.WriteLine("Server error trace correlation ID: {0}", spException.ServerErrorTraceCorrelationId ?? "N/A");
                Output.WriteLine("Server error type name: {0}", spException.ServerErrorTypeName ?? "N/A");
                Output.WriteLine("Server error value: {0}", spException.ServerErrorValue ?? "N/A");
                var serverStackTrace = spException.ServerStackTrace;
                if (string.IsNullOrWhiteSpace(serverStackTrace))
                {
                    serverStackTrace = "N/A";
                }
                Output.WriteLine("Server stack trace: {0}", serverStackTrace);
            }
            catch (Exception exception)
            {
                ConsoleHelpers.SetErrorColours();
                Output.WriteLine(exception.Message);
                Output.WriteLine(exception.StackTrace);
            }
            finally
            {
                SharePoint.Dispose();
            }

            Console.ResetColor();
            Console.Write("Press enter to exit.");
            Console.ReadLine();
        }
    }
}
