using System;
using System.Diagnostics;
using System.Globalization;

namespace DocumentMigrationTool
{
    static class Output
    {
        private const string LOG_FILENAME_PREFIX = "Log";
        private const string LOG_FILENAME_EXTENSION = ".txt";

        static public void Initialise()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("=== Initialising logging");
            Console.ResetColor();

            Trace.Listeners.Clear();

            var logFilename = GenerateLogFilename(LOG_FILENAME_PREFIX);
            var logFileTraceListener = new TextWriterTraceListener(logFilename)
            {
                Name = "FileLogger",
                TraceOutputOptions = TraceOptions.ThreadId | TraceOptions.DateTime
            };

            var consoleTraceListener = new ConsoleTraceListener(false)
            {
                TraceOutputOptions = TraceOptions.DateTime
            };

            Trace.Listeners.Add(consoleTraceListener);
            Trace.Listeners.Add(logFileTraceListener);
            Trace.AutoFlush = true;

            Trace.WriteLine(string.Format("Logging initialised. Logs will be saved to '{0}'.", logFilename));
        }

        public static void Write(string str = "")
        {
            Trace.Write(str);
        }

        public static void Write(string str, params object[] args)
        {
            var formattedString = string.Format(str, args);
            Trace.Write(formattedString);
        }

        public static void WriteLine(string str = "")
        {
            Trace.WriteLine(str);
        }

        public static void WriteLine(string str, params object[] args)
        {
            var formattedString = string.Format(str, args);
            Trace.WriteLine(formattedString);
        }

        public static string GenerateLogFilename(string prefix)
        {
            return string.Format("{0}_{1}{2}",
                prefix,
                DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture),
                LOG_FILENAME_EXTENSION);
        }
    }
}
