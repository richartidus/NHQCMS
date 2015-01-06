using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common.Logging
{
    /// <summary>
    /// Interface system loggers the system must implement
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Log an information message
        /// </summary>
        /// <param name="message">Message to log</param>
        void Log(LogEntry logEntry);
    }
}
