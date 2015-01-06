using Nato.Cms.Models.Domain;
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
        //public NLogProxy(Logger logger)
        //{
        //    m_logger = logger;
        //}

        public NLogProxy(string scope)
        {
            m_logger = LogManager.GetLogger(scope);
        }

        /// <summary>
        /// Logs an entry
        /// </summary>
        /// <param name="logEntry">Entry to log</param>
        public void Log(LogEntry logEntry)
        {
            try
            {
                var logType = (LogEntry.LogType)Enum.Parse(typeof(LogEntry.LogType), logEntry.Level);

                switch (logType)
                {
                    case (LogEntry.LogType.Debug):
                        m_logger.Debug(logEntry.Message);
                        break;
                    case (LogEntry.LogType.Error):
                        m_logger.Error(logEntry.Message);
                        break;
                    case (LogEntry.LogType.Info):
                        m_logger.Info(logEntry.Message);
                        break;
                    case (LogEntry.LogType.Warn):
                        m_logger.Warn(logEntry.Message);
                        break;
                    default:
                        m_logger.Info(logEntry.Message);
                        break;
                }
            }
            catch (Exception)
            {}
        }
    }
}
