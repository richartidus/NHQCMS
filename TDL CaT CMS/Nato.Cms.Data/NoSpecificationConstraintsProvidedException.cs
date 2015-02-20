using System;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Exception thrown when specification builder is not provided with any expressions to build a specification with
    /// </summary>
    /// <remarks>
    /// This exception does not have any custom properties, 
    /// thus it does not implement ISerializable.
    /// </remarks>
    [Serializable]
    public sealed class NoSpecificationConstraintsProvidedException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NoSpecificationConstraintsProvidedExceptionException"/> class.
        /// </summary>
        public NoSpecificationConstraintsProvidedException() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NoSpecificationConstraintsProvidedExceptionException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        public NoSpecificationConstraintsProvidedException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NoSpecificationConstraintsProvidedExceptionException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="innerException">The inner exception.</param>
        public NoSpecificationConstraintsProvidedException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}