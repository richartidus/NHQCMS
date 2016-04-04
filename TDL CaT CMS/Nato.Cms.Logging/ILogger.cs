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

        void Fatal(string message);

        void Error(string message);

        void Warn(string message);

        void Trace(string message);

        void Info(string message);

        void Debug(string message);

        Guid LogUnhandledException(Exception ex);
    }
}
