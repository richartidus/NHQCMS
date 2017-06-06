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
        /// Initializes a new instance of the <see cref="BasePermissionException"/> class.
        /// </summary>
        public BasePermissionException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BasePermissionException"/> class.
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected BasePermissionException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
