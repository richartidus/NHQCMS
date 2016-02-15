using System;

namespace Nato.Cms.Common.Logging
{
    /// <summary>
    /// Represents a log event in the system.
    /// </summary>
    public class LogEntry
    {
        /// <summary>
        /// Levels of severity a log entry can have.
        /// </summary>
        public enum LogType
        {
            Off = 0, 

            Fatal = 1, 

            Error = 2, 

            Warn = 3, 

            Info = 4, 

            Debug = 5, 

            Trace = 6
        };

        /// <summary>
        /// The database ID for the log entry.
        /// </summary>
        public int Id { get; set; }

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
