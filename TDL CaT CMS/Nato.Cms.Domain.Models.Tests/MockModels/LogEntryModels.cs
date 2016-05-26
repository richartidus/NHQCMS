using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="LogEntry"/> models for use in tests.
    /// </summary>
    public static class LogEntryModels
    {
        /// <summary>
        /// Create and retrieve a valid log entry object.
        /// </summary>
        /// <param name="id">The Unique identifier for the log entry.</param>
        /// <param name="level">The error level of the log entry.</param>
        /// <param name="errorReference">The message of the log entry.</param>
        /// <returns>A new valid log entry object.</returns>
        public static LogEntry GetValidLogEntry(
            int id = 1,
            string level = "Info",
            string errorReference = "8245aa7f-f361-43b8-bcfb-101f4faa3d92")
        {
            var logEntry = new LogEntry(id)
            {
                Level = level,
                Message = "A test message.",
                Logger = "Test Logger",
                ErrorReference = errorReference,
                Time = DateTime.UtcNow
            };

            return logEntry;
        }
    }
}
