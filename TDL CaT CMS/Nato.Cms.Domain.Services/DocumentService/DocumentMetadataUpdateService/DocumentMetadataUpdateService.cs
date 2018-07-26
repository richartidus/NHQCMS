using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Base class for updating <see cref="DocumentMetadataUpdateService"/> entity metadata.
    /// </summary>
    /// <typeparam name="T"><see cref="DocumentMetadataUpdateService"/> that is being updated.</typeparam>
    public abstract class DocumentMetadataUpdateService<T>
        where T : Document
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentMetadataUpdateService{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentRevisionService">Service for interacting with SharePoint Revision files.</param>
        /// <param name="permissionChecker">Permission checker for checking permissions.</param>
        public DocumentMetadataUpdateService(UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService, IPermissionChecker permissionChecker)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (documentRevisionService == null)
            {
                throw new ArgumentNullException(nameof(documentRevisionService), "Document Revision Service cannot be null.");
            }

            if (permissionChecker == null)
            {
                throw new ArgumentNullException(nameof(permissionChecker), "Permission Checker cannot be null.");
            }

            UnitOfWork = unitOfWork;
            SharePointRevisionService = documentRevisionService;
            PermissionChecker = permissionChecker;
        }

        /// <summary>
        /// Gets or sets the unit of work for interaction with the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; set; }

        /// <summary>
        /// Gets or sets the service for interacting with SharePoint Revision files.
        /// </summary>
        protected IDocumentRevisionService SharePointRevisionService { get; set; }

        /// <summary>
        /// Gets or sets the service for handling the permissions of a document.
        /// </summary>
        protected IPermissionChecker PermissionChecker { get; set; }

        /// <summary>
        /// Update the metadata for a <see cref="ChangeProposal"/> document.
        /// </summary>
        /// <param name="document"> Document entity.</param>
        /// <param name="currentUser">The current user updating the metadata.</param>
        /// <exception cref="ModelInvalidException">Thrown if the provided model for the new details is invalid.</exception>
        public void UpdateMetadata(T document, User currentUser)
        {
            Validate(document, currentUser);

            // Fetch the current draft revision.
            var revisionToUpdate = document.GetUnpublishedRevision();

            // Check out, then back in, which will force a meta-data sync of any changes made.
            SharePointRevisionService.DraftCheckOut(revisionToUpdate, currentUser);
            var fileStream = SharePointRevisionService.DraftFileStream(revisionToUpdate, currentUser);
            SharePointRevisionService.DraftCheckIn(revisionToUpdate, fileStream, revisionToUpdate.DraftFile.Type, currentUser, "Updated Metadata", true);

            // If there is only one revision, we can also rename the file within SharePoint.
            if (document.Revisions.Count == 1)
            {
                SharePointRevisionService.UpdateRevisionFileName(revisionToUpdate, currentUser);
            }

            // Save the changes.
            UnitOfWork.GetRepository<T>().Save(document);
        }

        /// <summary>
        /// Validate the provided <see cref="DocumentMetadataUpdateService"/>.
        /// </summary>
        /// <param name="document">Document to validate.</param>T
        /// <param name="user">User performing the action.</param>
        protected virtual void Validate(T document, User user)
        {
            if (document.Classification.Name != Classification.PublicName
                && document.Releasability == null)
            {
                throw new ModelInvalidException("Releasability", "Cannot be null.");
            }

            ValidateCanEditMetadata(document, user);
        }

        /// <summary>
        /// Validate that the provided <see cref="User"/> has the permissions
        /// </summary>
        /// <param name="document">Document to determine if the user can edit metadata for.</param>
        /// <param name="user">User performing the operation.</param>
        /// <exception cref="UpdateMetadataPermissionException">Thrown when the user does not have the permission to update the metadata.</exception>
        private void ValidateCanEditMetadata(T document, User user)
        {
            var documentFactory = new DocumentPermissionServiceFactory(UnitOfWork, PermissionChecker, SharePointRevisionService);
            var service = documentFactory.GetServiceForDocument(document, user);
            var canEditMetadata = service.CanEditMetadata(document);
            if (canEditMetadata == false)
            {
                throw new UpdateMetadataPermissionException("User does not have the required permissions to update document metadata.");
            }
        }
    }
}
