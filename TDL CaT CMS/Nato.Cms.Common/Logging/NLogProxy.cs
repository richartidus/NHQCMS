using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common.Logging
{
    /// <summary>
    /// Proxy between the ILogger interface and Nlog library
    /// </summary>
    /// <remarks>All functionality is designed to silently fail</remarks>
    public class NLogProxy:ILogger
    {
        /// <summary>
        /// Nloggrt
        /// </summary>
        private Logger m_logger;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="loggerr"></param>
        public NLogProxy(Logger logger)
        {
            m_logger = logger;
        }


        /// <summary>
        /// Logs an entry
        /// </summary>
        /// <param name="logEntry">Entry to log</param>
        public void Log(LogEntry logEntry)
        {
            try
            {
                switch (logEntry.Type)
                {
                    case (LogEntryType.Debug):
                        m_logger.Debug(logEntry.Message, logEntry.Exception);
                        break;
                    case (LogEntryType.Error):
                        m_logger.Error(logEntry.Message, logEntry.Exception);
                        break;
                    case (LogEntryType.Information):
                        m_logger.Info(logEntry.Message, logEntry.Exception);
                        break;
                    case (LogEntryType.Warning):
                        m_logger.Warn(logEntry.Message, logEntry.Exception);
                        break;
                }
            }
            catch (Exception)
            {}
        }
    }
}
