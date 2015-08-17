using System;

namespace DocumentMigrationTool
{
    static class ConsoleHelpers
    {
        public static void WriteTitle(string title)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(new string('=', title.Length + (4 * 2)));
            Console.WriteLine("=== {0} ===", title);
            Console.WriteLine(new string('=', title.Length + (4 * 2)));
            Console.ResetColor();
        }

        public static void WriteSuccessString(string str)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(str);
            Console.ResetColor();
        }
    }
}
