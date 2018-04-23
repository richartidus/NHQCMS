using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Implementors of this interface can build a view model for a document
    /// </summary>
    internal interface IDocumentViewModelBuilder
    {
        /// <summary>
        /// Gets name of the view the model is for.
        /// </summary>
        string ViewName { get; }

        /// <summary>
        /// Builds a view model using the supplied document
        /// </summary>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="collaborationService">Service for collaboration on documents.</param>
        /// <param name="document">Document to build view model</param>
        /// <param name="user">User retrieving the view.</param>
        /// <param name="unitOfWork">The unit of work for interacting with the database.</param>
        /// <param name="logger">Logger for logging information.</param>
        /// <returns>Constructed view model.</returns>
        DocumentViewModel Build(
            IDocumentRevisionService documentRevisionService,
            IDocumentCollaborationService collaborationService,
            Document document,
            User user,
            UnitOfWork unitOfWork,
            ILogger logger);
    }
}
