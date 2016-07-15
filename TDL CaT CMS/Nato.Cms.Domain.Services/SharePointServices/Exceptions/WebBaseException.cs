using System;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.Domain.Services.SharePointServices.Exceptions
{
    /// <summary>
    /// Base exception for when an operation involving a SharePoint <see cref="Web"/> fails.
    /// </summary>
    [Serializable]
    public abstract class WebBaseException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebBaseException"/> class.
        /// </summary>
        /// <param name="webTitle">Title of the <see cref="Web"/> with the same name.</param>
        /// <param name="message">Message to pass to <see cref="Exception"/>.</param>
        protected WebBaseException(string webTitle, string message)
            : base(message)
        {
            WebTitle = webTitle;
        }

        /// <summary>
        /// Gets the title of the <see cref="Web"/> with the same name that caused the exception.
        /// </summary>
        public string WebTitle { get; private set; }
    }
}
