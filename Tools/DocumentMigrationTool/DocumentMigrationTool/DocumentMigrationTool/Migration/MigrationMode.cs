using System;
using System.IO;
using DocumentMigrationTool.Common;
using Microsoft.SharePoint.Client;

namespace DocumentMigrationTool.Migration
{
    class MigrationMode
    {
        public static void Run()
        {
            try
            {
                ConsoleHelpers.WriteTitle("Running in MIGRATION mode");
                
                Output.Write("This will perform the CMS migration. This should only be performed against a new instance of SharePoint and the CMS database. Are you sure you wish to continue? [Y/N]: ");
                var wantsToContinue = false;
                do
                {
                    var enteredKey = Console.ReadKey();
                    Console.WriteLine();

                    switch (enteredKey.Key)
                    {
                        case ConsoleKey.Y:
                            wantsToContinue = true;
                            break;
                        case ConsoleKey.N:
                            return;
                        default:
                            ConsoleHelpers.WriteWarningString("Enter Y to continue. Enter N to exit.");
                            break;
                    }
                } while (!wantsToContinue);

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
        }
    }
}
