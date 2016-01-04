using System;
using System.Diagnostics;
using System.Globalization;

namespace DocumentMigrationTool.Migration
{
    static class Output
    {
        private const string LOG_FILENAME_SUFFIX = "Main";
        private const string LOG_FILENAME_EXTENSION = ".txt";

        private static DateTime m_initialDateTime = DateTime.Now;

        static public void Initialise()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("=== Initialising logging");
            Console.ResetColor();

            Trace.Listeners.Clear();

            var logFilename = GenerateLogFilename(LOG_FILENAME_SUFFIX);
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
            Trace.WriteLine(string.Format("NATO Document Migration Tool for CMS v{0}", typeof(Nato.Cms.App.Web.BundleConfig).Assembly.GetName().Version));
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

        public static string GenerateLogFilename(string suffix)
        {
            return string.Format("Log_{0}_{1}{2}",
                m_initialDateTime.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture),
                suffix,
                LOG_FILENAME_EXTENSION);
        }
    }
}
