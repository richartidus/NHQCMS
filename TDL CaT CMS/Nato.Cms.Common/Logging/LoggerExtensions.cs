using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common.Logging
{
    /// <summary>
    /// Contains extensions methods for the <see cref="ILogger"/> interface.
    /// </summary>
    public static class LoggerExtensions
    {
        /// <summary>
        /// Logs a message as a fatal level event.
        /// </summary>
        /// <param name="logger">The logger to use.</param>
        /// <param name="message">Message to write to the log.</param>
        public static void Fatal(this ILogger logger, string message)
        {
            logger.Log(message, LogEntry.LogType.Fatal);
        }

        /// <summary>
        /// Logs a message as a error level event.
        /// </summary>
        /// <param name="logger">The logger to use.</param>
        /// <param name="message">Message to write to the log.</param>
        public static void Error(this ILogger logger, string message)
        {
            logger.Log(message, LogEntry.LogType.Error);
        }

        /// <summary>
        /// Logs a message as a warn level event.
        /// </summary>
        /// <param name="logger">The logger to use.</param>
        /// <param name="message">Message to write to the log.</param>
        public static void Warn(this ILogger logger, string message)
        {
            logger.Log(message, LogEntry.LogType.Warn);
        }

        /// <summary>
        /// Logs a message as a info level event.
        /// </summary>
        /// <param name="logger">The logger to use.</param>
        /// <param name="message">Message to write to the log.</param>
        public static void Info(this ILogger logger, string message)
        {
            logger.Log(message, LogEntry.LogType.Info);
        }

        /// <summary>
        /// Logs a message as a debug level event.
        /// </summary>
        /// <param name="logger">The logger to use.</param>
        /// <param name="message">Message to write to the log.</param>
        public static void Debug(this ILogger logger, string message)
        {
            logger.Log(message, LogEntry.LogType.Debug);
        }

        /// <summary>
        /// Logs a message as a trace level event.
        /// </summary>
        /// <param name="logger">The logger to use.</param>
        /// <param name="message">Message to write to the log.</param>
        public static void Trace(this ILogger logger, string message)
        {
            logger.Log(message, LogEntry.LogType.Trace);
        }

        /// <summary>
        /// Logs message to the log as the provided log level.
        /// </summary>
        /// <param name="logger">The logger to use.</param>
        /// <param name="message">Message to write to the log.</param>
        /// <param name="level">The severity of the event.</param>
        public static void Log(this ILogger logger, string message, LogEntry.LogType level)
        {
            var entry = new LogEntry()
            {
                Message = message,
                Level = level.ToString()
            };

            logger.Log(entry);
        }

        /// <summary>
        /// Logs message to the log as the provided log level.
        /// </summary>
        /// <param name="logger">The logger to use.</param>
        /// <param name="message">Message to write to the log.</param>
        /// <param name="level">The severity of the event.</param>
        /// <param name="reference">Unique reference id for the log entry.</param>
        public static void Log(this ILogger logger, string message, LogEntry.LogType level, string reference)
        {
            var entry = new LogEntry()
            {
                Message = message,
                Level = level.ToString(),
                ErrorReference = reference
            };

            logger.Log(entry);
        }

        /// <summary>
        /// Logs an unhandled exception, and returns the reference that has been associated with the log entry.
        /// </summary>
        /// <param name="logger">The logger service the entry will be stored using.</param>
        /// <param name="unhandledException">The exception that was unhandled.</param>
        /// <returns>GUID of the error reference assigned to the log entry.</returns>
        public static Guid LogUnhandledException(this ILogger logger, Exception unhandledException)
        {
            var logMessage = String.Format("Uncaught exception | {0}\n{1}",
                unhandledException.Message, unhandledException.StackTrace ?? "Null stack trace");
            var errorId = Guid.NewGuid();

            logger.Log(logMessage, LogEntry.LogType.Fatal, errorId.ToString());

            return errorId;
        }
    }
}
