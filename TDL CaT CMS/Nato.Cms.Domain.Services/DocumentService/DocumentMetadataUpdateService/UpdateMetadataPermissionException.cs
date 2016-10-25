using System;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Exception indicating that an operation updating document metatdata violated security permissions.
    /// </summary>
    [Serializable]
    public class UpdateMetadataPermissionException : BasePermissionException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMetadataPermissionException"/> class.
        /// </summary>
        /// <param name="message">Message for the exception</param>
        public UpdateMetadataPermissionException(string message)
            : base(message)
        {
        }
    }
}
