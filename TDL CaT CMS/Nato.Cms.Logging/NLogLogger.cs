using System;
using NLog;
using NLog.Common;

namespace Nato.Cms.Logging
{
    /// <summary>
    /// Proxy between the ILogger interface and NLog library.
    /// </summary>
    /// <remarks>All functionality is designed to silently fail.</remarks>
    public class NLogLogger : ILogger
    {
        /// <summary>
        /// The file name to use for NLog's internal log.
        /// </summary>
        private const string INTERNAL_LOG_FILE_NAME = "nlog.txt";

        /// <summary>
        /// Logger to use for logging operations.
        /// </summary>
        private Logger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="NLogLogger"/> class.
        /// </summary>
        /// <param name="logger">The logger to use for logs.</param>
        public NLogLogger(Logger logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NLogLogger"/> class.
        /// </summary>
        /// <param name="internalLogFolder">The folder which should contain the NLog internal log file.</param>
        /// <param name="scope">The scope the logger should be named after.</param>
        public NLogLogger(string internalLogFolder, string scope)
        {
            try
            {
                InternalLogger.LogFile = internalLogFolder + @"\" + INTERNAL_LOG_FILE_NAME;
                _logger = LogManager.GetLogger(scope);
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Logs an entry.
        /// </summary>
        /// <param name="logEntry">Entry to log.</param>
        public void Log(ILogEntry logEntry)
        {
                var logEventInfo = LogEntryToNLogEventInfo(logEntry, _logger);
                LogEntry(logEventInfo);
        }

        /// <summary>
        /// Logs a message as a fatal level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        public void Fatal(string message)
        {
            Log(message, LogType.Fatal);
        }

        /// <summary>
        /// Logs a message as a error level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        public void Error(string message)
        {
            Log(message, LogType.Error);
        }

        /// <summary>
        /// Logs a message as a warn level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        public void Warn(string message)
        {
            Log(message, LogType.Warn);
        }

        /// <summary>
        /// Logs a message as a info level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        public void Info(string message)
        {
            Log(message, LogType.Info);
        }

        /// <summary>
        /// Logs a message as a debug level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        public void Debug(string message)
        {
            Log(message, LogType.Debug);
        }

        /// <summary>
        /// Logs a message as a trace level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        public void Trace(string message)
        {
            Log(message, LogType.Trace);
        }

        /// <summary>
        /// Logs an unhandled exception, and returns the reference that has been associated with the log entry.
        /// </summary>
        /// <param name="unhandledException">The exception that was unhandled.</param>
        /// <returns>GUID of the error reference assigned to the log entry.</returns>
        public Guid LogUnhandledException(Exception unhandledException)
        {
            var logMessage = string.Format(
                "Uncaught exception | {0}\n{1}",
                unhandledException.Message,
                unhandledException.StackTrace ?? "Null stack trace");
            var errorId = Guid.NewGuid();

            Log(logMessage, LogType.Fatal, errorId.ToString());

            return errorId;
        }

        /// <summary>
        /// Log an entry, if the properties are in an acceptable state.
        /// </summary>
        /// <param name="logEntryInfo">Event info to log.</param>
        private void LogEntry(LogEventInfo logEntryInfo)
        {
            if (_logger != null && logEntryInfo != null)
            {
                try
                {
                    _logger.Log(logEntryInfo);
                }
                catch (Exception)
                { }
            }
        }

        /// <summary>
        /// Logs message to the log as the provided log level.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        /// <param name="level">The severity of the event.</param>
        private void Log(string message, LogType level)
        {
            var logEventInfo = NewLogEventInfo(null, level.ToString(), _logger?.Name, message);

            LogEntry(logEventInfo);
        }

        /// <summary>
        /// Logs message to the log as the provided log level.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        /// <param name="level">The severity of the event.</param>
        /// <param name="reference">Unique reference id for the log entry.</param>
        private void Log(string message, LogType level, string reference)
        {
            var logEventInfo = NewLogEventInfo(null, level.ToString(), _logger?.Name, message);
            logEventInfo.Properties["ErrorReference"] = reference;

            LogEntry(logEventInfo);
        }

        /// <summary>
        /// Converts a LogEntry object to an NLog LogEventInfo object.
        /// </summary>
        /// <param name="entry">The entry to convert from.</param>
        /// <param name="logger">The logger to use for the logger name.</param>
        /// <returns>LogEventInfo with data from LogEntry.</returns>
        private LogEventInfo LogEntryToNLogEventInfo(ILogEntry entry, Logger logger)
        {
            var logEventInfo = default(LogEventInfo);
            try
            {
                logEventInfo = NewLogEventInfo(entry.Time, entry.Level, logger.Name, entry.Message);
                logEventInfo.Properties["ErrorReference"] = entry.ErrorReference;
            }
            catch (Exception)
            { }

            return logEventInfo;
        }

        /// <summary>
        /// Retrieve a new <see cref="LogEventInfo"/> object from the properties provided.
        /// </summary>
        /// <param name="time">The time that the log event was logged.</param>
        /// <param name="level">The level of severity of the log event.</param>
        /// <param name="loggerName">The name of the logger that is to log the event.</param>
        /// <param name="message">Message of the log event.</param>
        /// <returns>A new <see cref="LogEventInfo"/> object constructed from the properties provided.</returns>
        private LogEventInfo NewLogEventInfo(DateTime? time, string level, string loggerName, string message)
        {
            var logEventInfo = new LogEventInfo
            {
                TimeStamp = GetCurrentTimeIfNull(time),
                Level = LogTypeToNLogLevel(level.ToString()),
                LoggerName = loggerName,
                Message = message,
            };

            return logEventInfo;
        }

        /// <summary>
        /// Converts a null DateTime to the current DateTime.
        /// </summary>
        /// <param name="entryDateTime">The DateTime to check for null.</param>
        /// <returns>The passed DateTime if it exists. The current DateTime if null is passed.</returns>
        private DateTime GetCurrentTimeIfNull(DateTime? entryDateTime)
        {
            if (entryDateTime == null)
            {
                entryDateTime = DateTime.UtcNow;
            }

            return entryDateTime.Value;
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
                case "Fatal":
                    logLevel = LogLevel.Fatal;
                    break;
                case "Error":
                    logLevel = LogLevel.Error;
                    break;
                case "Warn":
                    logLevel = LogLevel.Warn;
                    break;
                case "Info":
                    logLevel = LogLevel.Info;
                    break;
                case "Debug":
                    logLevel = LogLevel.Debug;
                    break;
                case "Trace":
                    logLevel = LogLevel.Trace;
                    break;
            }

            return logLevel;
        }
    }
}
