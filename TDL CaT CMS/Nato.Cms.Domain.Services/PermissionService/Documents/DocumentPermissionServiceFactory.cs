using System;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    /// <summary>
    /// Factory for getting the correct document permission service for a document.
    /// </summary>
    public class DocumentPermissionServiceFactory
    {
        /// <summary>
        /// The permission checker to use for checking permissions.
        /// </summary>
        private readonly IPermissionChecker _permissionChecker;

        /// <summary>
        /// Service for interaction with <see cref="Revision"/> entities.
        /// </summary>
        private readonly IDocumentRevisionService _revisionService;

        /// <summary>
        /// Repository for database interaction
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentPermissionServiceFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="permissionChecker">The permission checker the services will use.</param>
        /// <param name="revisionService">Service for interaction with <see cref="Revision"/> entities.</param>
        public DocumentPermissionServiceFactory(
            UnitOfWork unitOfWork,
            IPermissionChecker permissionChecker,
            IDocumentRevisionService revisionService)
        {
            _permissionChecker = permissionChecker;
            _unitOfWork = unitOfWork;
            _revisionService = revisionService;
        }

        /// <summary>
        /// Gets the correct document permissions service for the passed document.
        /// </summary>
        /// <param name="document">The document to get the permission service of.</param>
        /// <param name="user">The user that the permission service is being created for.</param>
        /// <returns>The permission service for the document.</returns>
        public IDocumentPermissionService GetServiceForDocument(Document document, User user)
        {
            var documentPermissionService = default(IDocumentPermissionService);

            if (document is CapabilityTeamDocument)
            {
                documentPermissionService = new CapabilityTeamDocumentPermissionService(
                    _permissionChecker,
                    _revisionService,
                    user);
            }
            else if (document is GeneralDocument)
            {
                documentPermissionService = new GeneralDocumentPermissionService(
                    _permissionChecker,
                    _revisionService,
                    user);
            }
            else if (document is ImsDocument)
            {
                documentPermissionService = new ImsDocumentPermissionService(
                    _unitOfWork,
                    _permissionChecker,
                    _revisionService,
                    user);
            }
            else
            {
                throw new NotImplementedException(
                    string.Format(
                        "Document type '{0}' does not have a permission service implemented.",
                        document.GetType().FullName));
            }

            return documentPermissionService;
        }
    }
}
