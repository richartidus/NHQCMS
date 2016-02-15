using System;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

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
        private readonly IPermissionChecker m_permissionChecker;

        /// <summary>
        /// The user to check the permissions of.
        /// </summary>
        private readonly SystemUser m_systemUser;

        /// <summary>
        /// Repository for database interaction
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Creates a new factory to get document permission services for a document.
        /// </summary>
        /// <param name="permissionChecker">The permission checker the services will use.</param>
        /// <param name="systemUser">The user to check the permissions against.</param>
        public DocumentPermissionServiceFactory(
            UnitOfWork unitOfWork, 
            IPermissionChecker permissionChecker, 
            SystemUser systemUser)
        {
            m_permissionChecker = permissionChecker;
            m_systemUser = systemUser;
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the correct document permissions service for the passed document.
        /// </summary>
        /// <param name="document">The document to get the permission service of.</param>
        /// <returns>The permission service for the document.</returns>
        public IDocumentPermissionService GetServiceForDocument(Document document)
        {
            var documentPermissionService = default(IDocumentPermissionService);

            if (document is CapabilityTeamDocument)
            {
                documentPermissionService = new CapabilityTeamDocumentPermissionService(
                    m_permissionChecker, 
                    m_systemUser);
            }
            else if (document is ImsDocument)
            {
                documentPermissionService = new ImsDocumentPermissionService(
                    m_unitOfWork, 
                    m_permissionChecker, 
                    m_systemUser);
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
