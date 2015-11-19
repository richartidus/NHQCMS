using System;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoService
{
    /// <summary>
    /// Exception thrown when the image provided to the ImsHeaderLogoService is invalid.
    /// </summary>
    public class ImsHeaderLogoImageException : Exception
    {
        /// <summary>
        /// Thrown when the image provided to the ImsHeaderLogoService is invalid.
        /// </summary>
        /// <param name="message">Details of why the image is invalid.</param>
        public ImsHeaderLogoImageException(string message) : base(message) { }
    }
}
