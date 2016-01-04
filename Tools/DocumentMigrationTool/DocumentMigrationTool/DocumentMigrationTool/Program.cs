using System;
using System.IO;
using DocumentMigrationTool.Common;
using DocumentMigrationTool.Migration;
using DocumentMigrationTool.Verification;

namespace DocumentMigrationTool
{
    static class Program
    {
        static void Main()
        {
            Console.WriteLine("Using configuration file '{0}'.", Path.GetFileName(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile));
            Console.WriteLine();

            Output.Initialise();
            Repositories.Initialise();
            SharePoint.Initialise();

            ConsoleHelpers.WriteTitle("Select tool mode");
            var continueRunning = default(bool);
            do
            {
                continueRunning = false;

                Console.WriteLine("M = Migration mode\nV = Verification mode\nCTRL + C = Exit");
                Console.Write("Type mode to run in: ");
                switch (Console.ReadKey().Key)
                {
                    case ConsoleKey.M:
                        Console.Write("\n");
                        MigrationMode.Run();
                        break;
                    case ConsoleKey.V:
                        Console.Write("\n");
                        VerificationMode.Run();
                        break;
                    default:
                        ConsoleHelpers.WriteWarningString("\nInvalid selection.\n");
                        continueRunning = true;
                        break;
                }
            } while (continueRunning);

            Console.ResetColor();
            Console.Write("Press enter to exit.");
            Console.ReadLine();
        }
    }
}
