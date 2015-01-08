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
        /// Logger to use for logging operations.
        /// </summary>
        private Logger m_logger;

        /// <summary>
        /// Gets a new instance of NLogProxy using the passed logger as the logger.
        /// </summary>
        /// <param name="logger">The logger to use for logs.</param>
        public NLogProxy(Logger logger)
        {
            m_logger = logger;
        }

        /// <summary>
        /// Gets a new instance of an NLog logger using the passed scope as the logger name.
        /// </summary>
        /// <param name="internalLogFolder">The folder which should contain the NLog internal log file.</param>
        /// <param name="scope">The scope the logger should be named after.</param>
        public NLogProxy(string internalLogFolder, string scope)
        {
            try
            {
                InternalLogger.LogFile = internalLogFolder + @"\" + INTERNAL_LOG_FILE_NAME;
                m_logger = LogManager.GetLogger(scope);
            }
            catch (Exception) { }
        }

        /// <summary>
        /// Logs an entry.
        /// </summary>
        /// <param name="logEntry">Entry to log.</param>
        public void Log(LogEntry logEntry)
        {
            try
            {
                var logEventInfo = LogEntryToNLogEventInfo(logEntry, m_logger);
                m_logger.Log(logEventInfo);
            }
            catch (Exception) { }
        }

        /// <summary>
        /// Converts a LogEntry object to an NLog LogEventInfo object.
        /// </summary>
        /// <param name="entry">The entry to convert from.</param>
        /// <param name="logger">The logger to use for the logger name.</param>
        /// <returns>LogEventInfo with data from LogEntry.</returns>
        private LogEventInfo LogEntryToNLogEventInfo(LogEntry entry, Logger logger)
        {
            var logEventInfo = new LogEventInfo
            {
                TimeStamp = GetCurrentTimeIfNull(entry.Time),
                Level = LogTypeToNLogLevel(entry.Level),
                LoggerName = logger.Name,
                Message = entry.Message,
            };
            
            logEventInfo.Properties["ErrorReference"] = entry.ErrorReference;

            return logEventInfo;
        }

        /// <summary>
        /// Converts a null DateTime to the current DateTime.
        /// </summary>
        /// <param name="entryDateTime">The DateTime to check for null.</param>
        /// <returns>The passed DateTime if it exists. The current DateTime if null is passed.</returns>
        private DateTime GetCurrentTimeIfNull(DateTime entryDateTime)
        {
            if (entryDateTime == default(DateTime))
            {
                entryDateTime = DateTime.Now;
            }

            return entryDateTime;
        }

        /// <summary>
        /// Converts a LogType to an NLog LogLevel.
        /// </summary>
        /// <param name="type">The LogType to convert from.</param>
        /// <returns>LogLevel representation of the passed type.</returns>
        private LogLevel LogTypeToNLogLevel(string type)
        {
            var logLevel = default(LogLevel);

            switch (type)
            {
                case ("Fatal"):
                    logLevel = LogLevel.Fatal;
                    break;
                case ("Error"):
                    logLevel = LogLevel.Error;
                    break;
                case ("Warn"):
                    logLevel = LogLevel.Warn;
                    break;
                case ("Info"):
                    logLevel = LogLevel.Info;
                    break;
                case ("Debug"):
                    logLevel = LogLevel.Debug;
                    break;
                case ("Trace"):
                    logLevel = LogLevel.Trace;
                    break;
            }

            return logLevel;
        }
    }
}
