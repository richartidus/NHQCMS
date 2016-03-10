using System.Linq;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Service to get revision permissions.
    /// </summary>
    public class RevisionPermissionService
    {
        /// <summary>
        /// The revision to check user permissions against.
        /// </summary>
        private readonly Revision m_revision;

        /// <summary>
        /// The user to check revision permissions against.
        /// </summary>
        private readonly SystemUser m_user;

        /// <summary>
        /// Gets a revision permission service for a revision.
        /// </summary>
        /// <param name="revision">The revision to check the permissions of.</param>
        /// <param name="user">The user to check the permission of.</param>
        public RevisionPermissionService(Revision revision, SystemUser user)
        {
            m_revision = revision;
            m_user = user;
        }

        /// <summary>
        /// Checks to see if the user the service is for is an active collaborator on the revision.
        /// </summary>
        /// <returns>True if the user is a collaborator, false otherwise.</returns>
        public bool UserIsActiveCollaborator()
        {
            var isActiveCollabortor = m_revision.ActiveCollaboration != null &&
                   m_revision.ActiveCollaboration.Collaborators.Any(
                       collaborator => collaborator.User.Id == m_user.CmsUser.Id);

            var isOriginatorOfCollaboration = m_revision.ActiveCollaboration != null &&
                m_revision.ActiveCollaboration.OriginatorUser.Id == m_user.CmsUser.Id;

            return isActiveCollabortor || isOriginatorOfCollaboration;
        }
    }
}
