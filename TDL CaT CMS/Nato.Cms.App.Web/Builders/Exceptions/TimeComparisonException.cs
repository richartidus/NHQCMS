using System;

namespace Nato.Cms.App.Web.Builders.Exceptions
{
    /// <summary>
    /// Custom exception for when a date/time comparison is flagged as incorrect.
    /// </summary>
    [Serializable]
    public class TimeComparisonException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TimeComparisonException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="paramName">Name of the parameter that caused the exception.</param>
        public TimeComparisonException(string message, string paramName)
            : base($"{message} | Parameter : {paramName}")
        {
            ParamName = paramName;
        }

        /// <summary>
        /// Gets the name of the parameter that caused the exception.
        /// </summary>
        public string ParamName { get; private set; }
    }
}