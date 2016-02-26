using System;

namespace Nato.Cms.SharePointIntegration.Exceptions
{
    /// <summary>
    /// Thrown when a requested property does not exist.
    /// </summary>
    public class MissingPropertyException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MissingPropertyException"/> class.
        /// </summary>
        /// <param name="message">Description of why exception was thrown.</param>
        public MissingPropertyException(string message)
            : base(message)
        {
        }
    }
}
