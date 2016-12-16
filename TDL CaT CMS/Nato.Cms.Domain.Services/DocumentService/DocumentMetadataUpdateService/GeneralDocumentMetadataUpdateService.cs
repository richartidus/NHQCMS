using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Update service for updating the metadata for a <see cref="GeneralDocument"/> entity.
    /// </summary>
    public class GeneralDocumentMetadataUpdateService : DocumentMetadataUpdateService<GeneralDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentMetadataUpdateService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentRevisionService">Service for interacting with SharePoint Revision files.</param>
        /// <param name="permissionChecker">Permission checker for checking permissions.</param>
        public GeneralDocumentMetadataUpdateService(UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService, IPermissionChecker permissionChecker)
            : base(unitOfWork, documentRevisionService, permissionChecker)
        {
        }

        /// <summary>
        /// Validate the provided document is in a valid state.
        /// </summary>
        /// <param name="document"><see cref="GeneralDocument"/> to update.</param>
        /// <param name="user">The user that is performing the operation.</param>
        protected override void Validate(GeneralDocument document, User user)
        {
            base.Validate(document, user);

            var modelErrors = new Dictionary<string, string>();

            ValidateDocumentNumberIsUnique(document, user, modelErrors);

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Validate that the provided document's number is unique.
        /// </summary>
        /// <param name="document">Document to validate that its number is unique.</param>
        /// <param name="user">User that is performing the operation.</param>
        /// <param name="modelErrors">Model errors to add to.</param>
        private void ValidateDocumentNumberIsUnique(GeneralDocument document, User user, Dictionary<string, string> modelErrors)
        {
            if (document.DocumentNumberGenerationType == DocumentNumberGenerationType.Generated)
            {
                var containsDocumentNumberBase = UnitOfWork.GetRepository<GeneralDocument>()
                  .Get()
                  .Any(doc =>
                      doc.DocumentNumberGenerationType == DocumentNumberGenerationType.Generated &&
                      doc.DocumentNumberBase == document.DocumentNumberBase &&
                      doc.Title == document.Title &&
                      doc.Id != document.Id);

                if (containsDocumentNumberBase)
                {
                    modelErrors.Add(nameof(Document.DocumentNumber), $"A General Document with a number of '{document.DocumentNumber}' already exists.");
                }
            }
        }
    }
}
