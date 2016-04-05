using System;
using Nato.Cms.Logging;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a log event in the system.
    /// </summary>
    public class LogEntry : DataStoreEntityBase, ILogEntry
    {
        /// <summary>
        /// The database ID for the log entry.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Level of severity for the log entry.
        /// </summary>
        public string LogType { get; set; }

        /// <summary>
        /// The time the event occurred at.
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// The severity of the event.
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// The logger that produced the event.
        /// </summary>
        public string Logger { get; set; }

        /// <summary>
        /// The message for the event.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Optional reference number for the error.
        /// </summary>
        public string ErrorReference { get; set; }
    }
}
