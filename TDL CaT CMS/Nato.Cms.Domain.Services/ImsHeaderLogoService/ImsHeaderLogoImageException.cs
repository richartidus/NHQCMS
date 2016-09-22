using System;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService
{
    /// <summary>
    /// Exception thrown when the image provided to the ImsHeaderLogoService is invalid.
    /// </summary>
    public class ImsHeaderLogoImageException : Exception
    {
        /// <summary>
        /// Thrown when the image provided to the ImsHeaderLogoService is invalid.
        /// </summary>
        /// <param name="message">
        /// Details of why the image is invalid.
        /// May be shown to the user, so do not include sensitive information.
        /// </param>
        public ImsHeaderLogoImageException(string message)
            : base(message)
        {
        }
    }
}
