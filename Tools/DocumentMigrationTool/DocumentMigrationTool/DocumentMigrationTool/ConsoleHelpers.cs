using System;

namespace DocumentMigrationTool
{
    static class ConsoleHelpers
    {
        public static void WriteTitle(string title)
        {
            Output.WriteLine();
            Output.WriteLine("=== {0} ===", title);
        }

        public static void WriteSuccessString(string str)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(str);
            Console.ResetColor();
        }
    }
}
