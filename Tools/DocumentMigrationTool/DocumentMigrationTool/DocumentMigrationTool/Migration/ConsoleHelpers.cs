using System;

namespace DocumentMigrationTool.Migration
{
    static class ConsoleHelpers
    {
        public static void SetErrorColours()
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
        }

        public static void WriteTitle(string title)
        {
            Console.ForegroundColor = ConsoleColor.White;

            Output.WriteLine();
            Output.WriteLine("=== {0}", title);

            Console.ResetColor();
        }

        public static void WriteSuccessString(string str)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Output.WriteLine(str);

            Console.ResetColor();
        }

        public static void WriteWarningString(string str)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;

            Output.WriteLine(str);

            Console.ResetColor();
        }
    }
}
