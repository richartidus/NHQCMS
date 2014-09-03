using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common.Logging
{
    /// <summary>
    /// Proxy between the ILogger interface and Nlog library
    /// </summary>
    public class NLogProxy:ILogger
    {
        /// <summary>
        /// Nloggrt
        /// </summary>
        private Logger m_logger;

        /// <summary>
        /// Logs an entry
        /// </summary>
        /// <param name="logEntry">Entry to log</param>
        public void Log(LogEntry logEntry)
        {
            throw new NotImplementedException();
        }
    }
}
