using Nato.Cms.Models.Domain;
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
                Level = LogEntry.LogType.Info.ToString()
            };

            logger.Log(entry);
        }

        /// <summary>
        /// Logs message to the log
        /// </summary>
        /// <param name="logger">Logger to use</param>
        /// <param name="message">Message</param>
        /// <param name="entryType">Entry type</param>
        public static void Log(this ILogger logger,string message, LogEntry.LogType entryType)
        {
            var entry = new LogEntry()
            {
                Message = message,
                Level = entryType.ToString()
            };

            logger.Log(entry);
        }
    }
}
