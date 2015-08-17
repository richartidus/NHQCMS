using System;
using System.IO;

namespace DocumentMigrationTool
{
    static class Logging
    {
        private const string LOG_FILENAME = "Log.txt";

        private static StreamWriter m_logStream;

        public static void Initialise()
        {
            ConsoleHelpers.WriteTitle("Initialising logging...");

            Console.WriteLine("Checking for existing log file named '{0}'.", LOG_FILENAME);
            if (File.Exists(LOG_FILENAME))
            {

            }

            m_logStream = new StreamWriter(new FileStream(LOG_FILENAME, FileMode.OpenOrCreate, FileAccess.Write));
            Console.WriteLine("Initialised log file '{0}'. The log can be found in the same directory as this application.", LOG_FILENAME);
        }

        public static void WriteLine(string str, params object[] arg)
        {
            m_logStream.WriteLine(str, arg);
        }

        public static void Close()
        {
            if (m_logStream != null)
            {
                m_logStream.Close();
            }
        }
    }
}
