using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.DocumentService.Interfaces
{
    /// <summary>
    /// Interface for <see cref="ImsDocumentViewConfigurationService"/>.
    /// </summary>
    public interface IImsDocumentViewConfigurationService : IBaseDbEntityService<ImsDocumentViewConfiguration>
    {
        /// <summary>
        /// Method for checking to see if a document has been flagged as archived.
        /// </summary>
        /// <param name="document">The document to check.</param>
        /// <returns>True or false.</returns>
        bool IsShownInList(ImsDocument document);

        /// <summary>
        /// Method hiding a <see cref="ImsDocument"/> from the list.
        /// </summary>
        /// <param name="document">The document to hide from the list.</param>
        /// <param name="shownInList">The view status to set.</param>
        void SetViewStatus(ImsDocument document, bool shownInList);

        /// <summary>
        /// Method for getting the view configuration for the given document.
        /// </summary>
        /// <param name="document">The document to get the configuration for.</param>
        /// <returns>The view configuration for the document.</returns>
        ImsDocumentViewConfiguration GetConfiguration(ImsDocument document);
    }
}
