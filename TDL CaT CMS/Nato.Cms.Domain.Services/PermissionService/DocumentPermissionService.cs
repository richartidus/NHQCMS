using System;
using System.Linq.Expressions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Service to check the permissions between a user and document.
    /// </summary>
    public class DocumentPermissionService
    {
        /// <summary>
        /// Permission Checker to use for account permission checks.
        /// </summary>
        private readonly IPermissionChecker m_permissionChecker;

        /// <summary>
        /// The user the permission checks are for.
        /// </summary>
        private readonly SystemUser m_user;

        /// <summary>
        /// Creates a new documents permission service for the passed user.
        /// </summary>
        /// <param name="permissionChecker">The permission checker service to use for checking permissions.</param>
        /// <param name="user">The user the document permission service is for.</param>
        public DocumentPermissionService(IPermissionChecker permissionChecker, SystemUser user)
        {
            m_permissionChecker = permissionChecker;
            m_user = user;
        }

        /// <summary>
        /// Checks that the current user has the correct document permission from a document property. Throws if they do not.
        /// </summary>
        /// <param name="document">The document the user is attempting to view.</param>
        /// <param name="permissionToCheck">The document property containing the required permission.</param>
        public void ValidateUserHasDocumentPermissionFromProperty(Document document, Expression<Func<Document, Permission>> permissionToCheck)
        {
            var requiredPermission = permissionToCheck.Compile()(document);
            ValidateUserHasDocumentPermission(document, requiredPermission);
        }

        /// <summary>
        /// Checks that the current user has the correct document permission. Throws if they do not.
        /// </summary>
        /// <param name="document">The document the user is attempting to view.</param>
        /// <param name="requiredPermission">The permission the current user must have for the document.</param>
        public void ValidateUserHasDocumentPermission(Document document, Permission requiredPermission)
        {
            var usersGroupAccount = GetUserGroupAccountForDocument(document);

            if (!m_permissionChecker.HasPermission(usersGroupAccount, requiredPermission))
            {
                throw new MissingPermissionException(string.Format(
                    "User ID '{0}' does not have the permission '{1}' for document '{2}' ({3}).",
                    m_user.CmsUser.Id, EnumHelper.GetValueDisplayName<Permission>(requiredPermission), document.Id, document.Type.Name));
            }
        }

        /// <summary>
        /// Gets the users account for the document.
        /// </summary>
        /// <param name="document">The document to get the group account of.</param>
        /// <returns>Group account for the user this service is for and for the group the document is for.</returns>
        private Account GetUserGroupAccountForDocument(Document document)
        {
            return m_user.GetAccountForGroup(document.SubmittedTo());
        }
    }
}
