using System;
using System.IO;
using DocumentMigrationTool.Common;
using DocumentMigrationTool.Migration;
using DocumentMigrationTool.SuperUserCreation;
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

                Output.WriteLine("M = Migration mode\nU = SuperUser Creation mode\nV = Verification mode\nCTRL + C = Exit");
                Output.Write("Type mode to run in: ");
                switch (Console.ReadKey().Key)
                {
                    case ConsoleKey.M:
                        Output.Write("\n");
                        MigrationMode.Run();
                        break;
                    case ConsoleKey.V:
                        Output.Write("\n");
                        VerificationMode.Run();
                        break;
                    case ConsoleKey.U:
                        Output.Write("\n");
                        SuperUserCreationMode.Run();
                        break;
                    default:
                        ConsoleHelpers.WriteWarningString("\nInvalid selection.\n");
                        continueRunning = true;
                        break;
                }
            } while (continueRunning);

            Console.ResetColor();
            Output.Write("Press enter to exit.");
            Console.ReadLine();
        }
    }
}
