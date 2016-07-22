using System;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.Domain.Services.SharePointServices.Exceptions
{
    /// <summary>
    /// Exception thrown when creating a SharePoint <see cref="Web"/> with the same title as one that already exists.
    /// </summary>
    [Serializable]
    public class DocumentOwnerWebExistsException : WebBaseException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwnerWebExistsException"/> class.
        /// </summary>
        /// <param name="webTitle">Title of the <see cref="Web"/> with the same name.</param>
        public DocumentOwnerWebExistsException(string webTitle)
            : base(webTitle, $"SharePoint {nameof(Web)} with name '{webTitle}' already exists.")
        {
        }
    }
}
