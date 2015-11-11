using System.Linq;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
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
        private readonly CapabilityTeamDocumentRevision m_revision;

        /// <summary>
        /// The user to check revision permissions against.
        /// </summary>
        private readonly SystemUser m_user;

        /// <summary>
        /// Gets a revision permission service for a revision.
        /// </summary>
        /// <param name="revision">The revision to check the permissions of.</param>
        /// <param name="user">The user to check the permission of.</param>
        public RevisionPermissionService(CapabilityTeamDocumentRevision revision, SystemUser user)
        {
            m_revision = revision;
            m_user = user;
        }

        /// <summary>
        /// Checks if the user can view the revision this service is for.
        /// Throws if the user cannot view the revision.
        /// </summary>
        /// <exception cref="BasePermissionException">User does not have permission to view the revision.</exception>
        public void CheckUserCanView()
        {
            if (!UserIsActiveCollaborator())
            {
                ValidateUserInRevisionGroup();
                ValidateUserInRevisionReleasability();
            }

            if (m_revision.Status == RevisionStatus.Draft || m_revision.Status == RevisionStatus.ApprovalPending)
            {
                ValidateUserInRevisionOriginator();
            }
        }

        /// <summary>
        /// Checks to see if the user the service is for is an active collaborator on the revision.
        /// </summary>
        /// <returns>True if the user is a collaborator, false otherwise.</returns>
        public bool UserIsActiveCollaborator()
        {
            return m_revision.ActiveCollaboration != null &&
                m_revision.ActiveCollaboration.Collaborators.Any(collaborator => collaborator.User.Id == m_user.CmsUser.Id);
        }

        /// <summary>
        /// Checks to make sure the revision is releasable to the user's nationality.
        /// </summary>
        /// <exception cref="ReleasabilityPermissionException">Thrown if the revision is not releasable to the user's nationality.</exception>
        private void ValidateUserInRevisionReleasability()
        {
            if (!m_user.Nationality.IsInReleasability(m_revision.Releasability))
            {
                throw new ReleasabilityPermissionException(string.Format(
                    "User's nationality of '{0}' does not belong to the revision's releasability of '{1}'.",
                    m_user.Nationality.Name, m_revision.Releasability));
            }
        }

        /// <summary>
        /// Checks to make sure that the passed user is in the same group as the revision.
        /// </summary>
        /// <exception cref="GroupPermissionException">Thrown if user does not have permission within the revision's group.</exception>
        private void ValidateUserInRevisionGroup()
        {
            var revisionGroup = m_revision.Meeting.Group;

            if (!m_user.IsActiveInGroup(revisionGroup))
            {
                throw new GroupPermissionException(string.Format(
                    "User does not have an active account for the revision's group '{0}'.", revisionGroup));
            }
        }

        /// <summary>
        /// Checks to make sure that a user belongs to the same participating entity as the owner of a document.
        /// </summary>
        /// <exception cref="OriginatorPermissionException">Thrown if user does not belong to the same entity as the document originator.</exception>
        private void ValidateUserInRevisionOriginator()
        {
            var documentOriginator = m_revision.Document.Originator;

            if (m_user.ParticipatingEntity.Id != documentOriginator.Id)
            {
                throw new OriginatorPermissionException(string.Format(
                    "User's participating entity is not the same as the owner of the revision's document ('{0}').", documentOriginator));
            }
        }
    }
}
