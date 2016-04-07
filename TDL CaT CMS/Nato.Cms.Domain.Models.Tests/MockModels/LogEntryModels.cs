using Nato.Cms.Domain.Models;
using Nato.Cms.Logging;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="LogEntry"/> models for use in tests.
    /// </summary>
    public static class LogEntryModels
    {
        /// <summary>
        /// Create and retrieve a valid log entry object.
        /// </summary>
        /// <param name="id">The Unique identifier for the object.</param>
        /// <param name="level">The error level of the object.</param>
        /// <returns>A new valid log entry object.</returns>
        public static LogEntry GetValidLogEntry(int id = 1, string level = "Info")
        {
            var logEntry = new LogEntry(id)
            {
                Level = level,
                Message = "A Test Log Entry message.",
                Logger = "Test Logger"
            };

            return logEntry;
        }
    }
}
