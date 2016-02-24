using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Domain.Services.PermissionService.Exceptions
{
    /// <summary>
    /// Exception for when a user does not meet the permission requirements of a document.
    /// Other more specific exceptions extend this class.
    /// </summary>
    [Serializable]
    public class BasePermissionException : Exception
    {
        /// <summary>
        /// Exception thrown when user requests a document they do not have permission for.
        /// </summary>
        public BasePermissionException(string message)
            : base(message)
        {
        }

        protected BasePermissionException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
