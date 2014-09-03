using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common.Logging
{
    /// <summary>
    /// Constains extensions methods for the <see cref="ILogger"/> interface
    /// </summary>
    public static class LoggerExtensions
    {
        /// <summary>
        /// Log a simple information message
        /// </summary>
        /// <param name="logger">Logger to use</param>
        /// <param name="message">Message to write to log</param>
        public static void Log(this ILogger logger, string message)
        {
            var entry = new LogEntry()
            {
                Message = message,
                Type = LogEntryType.Information
            };

            logger.Log(entry);
        }

        /// <summary>
        /// Logs message to the log
        /// </summary>
        /// <param name="logger">Logger to use</param>
        /// <param name="message">Message</param>
        /// <param name="entryType">Entry type</param>
        public static void Log(this ILogger logger,string message, LogEntryType entryType)
        {
            var entry = new LogEntry()
            {
                Message = message,
                Type = entryType
            };

            logger.Log(entry);
        }

        /// <summary>
        /// Logs an exception as an error
        /// </summary>
        /// <param name="logger">Logger to use</param>
        /// <param name="exception">The exception</param>
        /// <param name="additionalInformation">Additional information about the error</param>
        public static void Log(this ILogger logger, Exception exception, string additionalInformation=null)
        {
            var entry = new LogEntry()
            {
                Message = additionalInformation,
                Exception = exception,
                Type = LogEntryType.Error
            };

            logger.Log(entry);
        }
    }
}
