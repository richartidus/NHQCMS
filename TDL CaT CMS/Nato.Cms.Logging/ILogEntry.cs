using System;

namespace Nato.Cms.Logging
{
    /// <summary>
    /// Represents a log event in the system.
    /// </summary>
    public interface ILogEntry
    {
        /// <summary>
        /// Gets or sets the optional reference number for the error.
        /// </summary>
        string ErrorReference { get; set; }

        /// <summary>
        /// Gets or sets the logger that produced the event.
        /// </summary>
        string Logger { get; set; }

        /// <summary>
        /// Gets or sets the level of severity for the log entry.
        /// </summary>
        string Level { get; set; }

        /// <summary>
        /// Gets or sets the message for the event.
        /// </summary>
        string Message { get; set; }

        /// <summary>
        /// Gets or sets the time the event occurred at.
        /// </summary>
        DateTimeOffset Time { get; set; }

        /// <summary>
        /// Gets the Log Type representation of the <see cref="Level"/> property.
        /// </summary>
        LogType LogType { get; }

        /// <summary>
        /// Gets or sets the username for the event.
        /// </summary>
        string Username { get; set; }
    }
}