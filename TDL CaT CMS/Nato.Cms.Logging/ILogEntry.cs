using System;

namespace Nato.Cms.Logging
{
    /// <summary>
    /// Represents a log event in the system.
    /// </summary>
    public interface ILogEntry
    {
        /// <summary>
        /// Optional reference number for the error.
        /// </summary>
        string ErrorReference { get; set; }

        /// <summary>
        /// The logger that produced the event.
        /// </summary>
        string Logger { get; set; }

        /// <summary>
        /// Level of severity for the log entry.
        /// </summary>
        string Level { get; set; }

        /// <summary>
        /// The message for the event.
        /// </summary>
        string Message { get; set; }

        /// <summary>
        /// The time the event occurred at.
        /// </summary>
        DateTime Time { get; set; }
    }
}