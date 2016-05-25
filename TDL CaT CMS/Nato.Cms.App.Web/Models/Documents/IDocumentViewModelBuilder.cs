using Microsoft.SharePoint.Client;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Implementors of this interface can build a view model for a document
    /// </summary>
    internal interface IDocumentViewModelBuilder
    {
        /// <summary>
        /// Name of the view the model is for
        /// </summary>
        string ViewName { get; }

        /// <summary>
        /// Builds a view model using the supplied document
        /// </summary>
        /// <param name="document">Document to build view model</param>
        DocumentViewModel Build(
            Document document,
            Domain.Models.User user,
            ClientContext sharePointContext,
            UnitOfWork unitOfWork,
            ILogger logger);
    }
}
