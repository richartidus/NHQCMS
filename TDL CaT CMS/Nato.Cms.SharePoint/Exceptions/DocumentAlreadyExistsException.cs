using System;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.Exceptions
{
    /// <summary>
    /// Thrown when a document already exists within SharePoint.
    /// </summary>
    [Serializable]
    public class DocumentAlreadyExistsException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAlreadyExistsException"/> class.
        /// </summary>
        /// <param name="inner">SharePoint <see cref="ServerException"/> causing this exception.</param>
        public DocumentAlreadyExistsException(ServerException inner)
            : base(inner.Message, inner)
        {
        }
    }
}
