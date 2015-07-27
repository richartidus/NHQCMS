using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Service to get document permissions.
    /// </summary>
    public class DocumentPermissionService
    {
        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private UnitOfWork m_unitOfWork;

        /// <summary>
        /// The document to check permissions against.
        /// </summary>
        private readonly Document m_document;

        /// <summary>
        /// Gets a document permission service for a document.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="document">Document to check permissions against.</param>
        public DocumentPermissionService(UnitOfWork unitOfWork, Document document)
        {
            m_unitOfWork = unitOfWork;
            m_document = document;
        }

        /// <summary>
        /// Checks if a user can view the document this service is for.
        /// </summary>
        /// <param name="user">User to check permissions for.</param>
        /// <returns>True if passed user can view the document, false otherwise.</returns>
        public void CheckUserCanView(SystemUser user)
        {
            ValidateUserInDocumentGroup(user);
        }

        /// <summary>
        /// Checks to make sure that the passed user is in the same group as the document.
        /// </summary>
        /// <param name="user">The user to check </param>
        private void ValidateUserInDocumentGroup(SystemUser user)
        {
            if (user.IsActiveInGroup(m_document.GetLatestRevision().Meeting.Group))
            {
                throw new BasePermissionException("User is not in the document's group.");
            }
        }
    }
}
