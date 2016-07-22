using Microsoft.SharePoint.Client;

namespace Nato.Cms.Domain.Services.SharePointServices.Exceptions
{
    /// <summary>
    /// Exception thrown when a SharePoint <see cref="Web"/> fails the be created.
    /// </summary>
    public class WebCreationException : WebBaseException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebCreationException"/> class.
        /// </summary>
        /// <param name="webTitle">Title of the <see cref="Web"/> that could not be created.</param>
        public WebCreationException(string webTitle)
            : base(webTitle, $"Unable to create SharePoint {nameof(Web)} with name '{webTitle}'.")
        {
        }
    }
}
