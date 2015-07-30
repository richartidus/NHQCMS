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
        /// The document to check user permissions against.
        /// </summary>
        private readonly Document m_document;

        /// <summary>
        /// The user to check document permissions against.
        /// </summary>
        private readonly SystemUser m_user;

        /// <summary>
        /// Gets a document permission service for a document.
        /// </summary>
        /// <param name="document">The document to check the permissions of.</param>
        /// <param name="user">The user to check the permission of.</param>
        public DocumentPermissionService(Document document, SystemUser user)
        {
            m_document = document;
            m_user = user;
        }

        /// <summary>
        /// Checks if the user can view the document this service is for.
        /// Throws if the user cannot view the document.
        /// </summary>
        /// <exception cref="BasePermissionException">User does not have permission to view the document.</exception>
        public void CheckUserCanView()
        {
            ValidateUserInDocumentGroup();
            ValidateUserInDocumentReleasability();
        }

        /// <summary>
        /// Checks to make sure the document is releasable to the user's nationality.
        /// </summary>
        /// <exception cref="ReleasabilityPermissionException">Thrown if the document is not releasable to the user's nationality.</exception>
        private void ValidateUserInDocumentReleasability()
        {
            if (!m_user.Nationality.Releasabilities.Contains(m_document.Releasability))
            {
                throw new ReleasabilityPermissionException(string.Format(
                    "User's nationality of '{0}' does not belong to the document's releasability of '{1}'.",
                    m_user.Nationality.Name, m_document.Releasability));
            }
        }

        /// <summary>
        /// Checks to make sure that the passed user is in the same group as the document.
        /// </summary>
        /// <exception cref="GroupPermissionException">Thrown if user does not have permission within the document's group.</exception>
        private void ValidateUserInDocumentGroup()
        {
            var documentGroup = m_document.GetLatestRevision().Meeting.Group;

            if (!m_user.IsActiveInGroup(documentGroup))
            {
                throw new GroupPermissionException(string.Format(
                    "User does not have an active account for the document's group '{0}'.", documentGroup));
            }
        }
    }
}
