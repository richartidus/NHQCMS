using Nato.Cms.Models.Domain;

namespace Nato.Cms.Common.Logging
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
        void Log(LogEntry logEntry);
    }
}