using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for interaction with <see cref="ImsDocumentViewConfiguration"/> entities.
    /// </summary>
    public class ImsDocumentViewConfigurationService : BaseDbEntityService<ImsDocumentViewConfiguration>, IImsDocumentViewConfigurationService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentViewConfigurationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public ImsDocumentViewConfigurationService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Method for checking to see if a document has been flagged as archived.
        /// </summary>
        /// <param name="document">The document to check.</param>
        /// <returns>True or false.</returns>
        public bool IsShownInList(ImsDocument document)
        {
            ValidateDocument(document);
            return GetConfiguration(document).ShowInList;
        }

        /// <summary>
        /// Method hiding a <see cref="ImsDocument"/> from the list.
        /// </summary>
        /// <param name="document">The document to hide from the list.</param>
        /// <param name="shownInList">The view status to set.</param>
        public void SetViewStatus(ImsDocument document, bool shownInList)
        {
            ValidateDocument(document);
            var configuration = GetConfiguration(document);
            configuration.ShowInList = shownInList;
            Save(configuration);
        }

        /// <summary>
        /// Method for getting the view configuration for the given document.
        /// </summary>
        /// <param name="document">The document to get the configuration for.</param>
        /// <returns>The view configuration for the document.</returns>
        public ImsDocumentViewConfiguration GetConfiguration(ImsDocument document)
        {
            ValidateDocument(document);
            return GetAll().SingleOrDefault(config => config.Document.Id == document.Id);
        }

        /// <summary>
        /// Validates the document is not null.
        /// </summary>
        /// <param name="document">The document to validate.</param>
        private void ValidateDocument(ImsDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document), "Cannot be null");
            }
        }
    }
}
