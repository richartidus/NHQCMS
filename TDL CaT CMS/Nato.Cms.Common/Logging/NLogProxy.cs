using Nato.Cms.Models.Domain;
using NLog;
using NLog.Common;
using System;

namespace Nato.Cms.Common.Logging
{
    /// <summary>
    /// Proxy between the ILogger interface and NLog library.
    /// </summary>
    /// <remarks>All functionality is designed to silently fail.</remarks>
    public class NLogProxy : ILogger
    {
        /// <summary>
        /// The file name to use for NLog's internal log.
        /// </summary>
        private const string INTERNAL_LOG_FILE_NAME = "nlog.txt";

        /// <summary>
        /// The absolute path to the NLog internal log file.
        /// </summary>
        private static string INTERNAL_LOG_FILE_PATH = AppDomain.CurrentDomain.GetData("DataDirectory").ToString() + @"\" + INTERNAL_LOG_FILE_NAME;

        /// <summary>
        /// Logger to use for logging operations.
        /// </summary>
        private Logger m_logger;

        /// <summary>
        /// Gets a new instance of an NLog logger using the passed scope as the logger name.
        /// </summary>
        /// <param name="scope">The scope the logger should be named after.</param>
        public NLogProxy(string scope)
        {
            InternalLogger.LogFile = INTERNAL_LOG_FILE_PATH;
            m_logger = LogManager.GetLogger(scope);
        }

        /// <summary>
        /// Logs an entry.
        /// </summary>
        /// <param name="logEntry">Entry to log.</param>
        public void Log(LogEntry logEntry)
        {
            try
            {
                var logType = (LogEntry.LogType)Enum.Parse(typeof(LogEntry.LogType), logEntry.Level);

                switch (logType)
                {
                    case (LogEntry.LogType.Fatal):
                        m_logger.Fatal(logEntry.Message);
                        break;
                    case (LogEntry.LogType.Error):
                        m_logger.Error(logEntry.Message);
                        break;
                    case (LogEntry.LogType.Warn):
                        m_logger.Warn(logEntry.Message);
                        break;
                    case (LogEntry.LogType.Info):
                        m_logger.Info(logEntry.Message);
                        break;
                    case (LogEntry.LogType.Debug):
                        m_logger.Debug(logEntry.Message);
                        break;
                    case (LogEntry.LogType.Trace):
                        m_logger.Trace(logEntry.Message);
                        break;
                }
            }
            catch (Exception) { }
        }
    }
}
