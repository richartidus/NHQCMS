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
        /// Gets or sets the time the event occurred at.
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// Gets or sets the severity of the event.
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// Gets or sets the logger that produced the event.
        /// </summary>
        public string Logger { get; set; }

        /// <summary>
        /// Gets or sets the message for the event.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the optional reference number for the error.
        /// </summary>
        public string ErrorReference { get; set; }
    }
}
