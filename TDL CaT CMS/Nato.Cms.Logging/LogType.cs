using Nato.Cms.Logging.Attributes;

namespace Nato.Cms.Logging
{
    /// <summary>
    /// Levels of severity a log entry can have.
    /// </summary>
    /// <remarks>
    /// Comments for each log level taken from NLog documentation:
    /// https://github.com/NLog/NLog/wiki/Log-levels
    /// </remarks>
    public enum LogType
    {
        /// <summary>
        /// Turn off logging.
        /// </summary>
        [ExcludeLog]
        Off = 0,

        /// <summary>
        /// Highest level: important stuff down.
        /// </summary>
        Fatal = 1,

        /// <summary>
        /// For example application crashes / exceptions.
        /// </summary>
        Error = 2,

        /// <summary>
        /// Incorrect behavior but the application can continue.
        /// </summary>
        Warn = 3,

        /// <summary>
        /// Normal behavior like mail sent, user updated profile etc.
        /// </summary>
        Info = 4,

        /// <summary>
        /// Executed queries, user authenticated, session expired.
        /// </summary>
        Debug = 5,

        /// <summary>
        /// Begin method X, end method X etc.
        /// </summary>
        Trace = 6
    }
}
