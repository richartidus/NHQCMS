using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common.Logging
{
    /// <summary>
    /// Represents an entry in a log
    /// </summary>
    public class LogEntry
    {
        /// <summary>
        /// Name of the module that created the log message
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// Log entry message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Exception related to the log message
        /// </summary>
        public Exception Exception { get; set; }

        /// <summary>
        ///Type of message
        /// </summary>
        public LogEntryType Type { get; set; }

    }
}
