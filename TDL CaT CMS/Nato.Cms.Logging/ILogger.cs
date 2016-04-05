using System;

namespace Nato.Cms.Logging
{
    /// <summary>
    /// Interface loggers must implement.
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Writes a log entry to the log.
        /// </summary>
        /// <param name="logEntry">The entry to store in the log.</param>
        void Log(ILogEntry logEntry);

        /// <summary>
        /// Logs a message as a fatal level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        void Fatal(string message);

        /// <summary>
        /// Logs a message as a error level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        void Error(string message);

        /// <summary>
        /// Logs a message as a warn level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        void Warn(string message);

        /// <summary>
        /// Logs a message as a trace level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        void Trace(string message);

        /// <summary>
        /// Logs a message as a info level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        void Info(string message);

        /// <summary>
        /// Logs a message as a debug level event.
        /// </summary>
        /// <param name="message">Message to write to the log.</param>
        void Debug(string message);

        /// <summary>
        /// Logs an unhandled exception, and returns the reference that has been associated with the log entry.
        /// </summary>
        /// <param name="unhandledException">The exception that was unhandled.</param>
        /// <returns>GUID of the error reference assigned to the log entry.</returns>
        Guid LogUnhandledException(Exception unhandledException);
    }
}
