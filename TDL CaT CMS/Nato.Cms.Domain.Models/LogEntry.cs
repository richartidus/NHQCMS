using System;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a log event in the system.
    /// </summary>
    public class LogEntry : DataStoreEntityBase, ILogEntry
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LogEntry"/> class.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        public LogEntry(int id = 0)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LogEntry"/> class.
        /// </summary>
        /// <remarks>Empty constructor required by Entity Framework.</remarks>
        protected LogEntry()
        {
        }

        /// <summary>
        /// Gets or sets the time the event occurred at.
        /// </summary>
        public DateTimeOffset Time { get; set; }

        /// <summary>
        /// Gets or sets the severity of the event.
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// Gets the Log Type representation of the <see cref="Level"/> property.
        /// </summary>
        public LogType LogType
        {
            get
            {
                return GetLogTypeForLevel();
            }
        }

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

        /// <summary>
        /// Gets or sets the username for the event.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Retrieve the <see cref="LogType"/> for the entity's <see cref="Level"/> property.
        /// </summary>
        /// <returns>Log Type representation of the entity's <see cref="Level"/> property.</returns>
        /// <exception cref="NotImplementedException">Thrown when the <see cref="Level"/> property is
        /// not supported by the <see cref="LogType"/> property.</exception>
        private LogType GetLogTypeForLevel()
        {
            var logType = default(LogType);
            switch (Level)
            {
                case "Fatal":
                    logType = LogType.Fatal;
                    break;
                case "Error":
                    logType = LogType.Error;
                    break;
                case "Warn":
                    logType = LogType.Warn;
                    break;
                case "Info":
                    logType = LogType.Info;
                    break;
                case "Debug":
                    logType = LogType.Debug;
                    break;
                case "Trace":
                    logType = LogType.Trace;
                    break;
                default:
                    throw new NotImplementedException($"Log Level Type {Level} has not been implemented.");
            }

            return logType;
        }
    }
}
