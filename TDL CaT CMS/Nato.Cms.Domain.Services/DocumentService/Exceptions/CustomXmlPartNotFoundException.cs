using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    /// <summary>
    /// Exception thrown when a Custom XML Part within OpenXML cannot be found.
    /// </summary>
    public class CustomXmlPartNotFoundException : Exception
    {
        /// <summary>
        /// Thrown when a requested Custom XML Part could not be found.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public CustomXmlPartNotFoundException(string message)
            : base(message)
        {
        }
    }
}
