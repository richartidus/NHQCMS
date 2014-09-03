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
                        m_logger.Debug(GenerateMessageFromEntry(logEntry), logEntry.Exception);
                        break;
                    case (LogEntryType.Error):
                        m_logger.Error(GenerateMessageFromEntry(logEntry), logEntry.Exception);
                        break;
                    case (LogEntryType.Information):
                        m_logger.Info(GenerateMessageFromEntry(logEntry), logEntry.Exception);
                        break;
                    case (LogEntryType.Warning):
                        m_logger.Warn(GenerateMessageFromEntry(logEntry), logEntry.Exception);
                        break;
                }
            }
            catch (Exception)
            {}
        }

        /// <summary>
        /// Generates the string for Nlog from the log entry
        /// </summary>
        /// <param name="logEntry">Log entry to add</param>
        /// <returns></returns>
        private string GenerateMessageFromEntry(LogEntry logEntry)
        {
            return string.Format("Module: {0} Message: {1}",logEntry.Module,logEntry.Message);           
        }

     
    }
}
