using System;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Thrown when an object does not have a <see cref="Group"/> set.
    /// </summary>
    [Serializable]
    public class MissingGroupException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MissingGroupException"/> class.
        /// </summary>
        public MissingGroupException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MissingGroupException"/> class.
        /// </summary>
        /// <param name="message">Description of why exception was thrown.</param>
        public MissingGroupException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MissingGroupException"/> class.
        /// </summary>
        /// <param name="message">Description of why exception was thrown.</param>
        /// <param name="inner">Inner exception that causes this exception.</param>
        public MissingGroupException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
