using System.Linq;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Models.Extensions
{
    public static class DocumentCollaborationExtensions
    {
        /// <summary>
        /// Return a boolean value as to whether the user can view the history of a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="documentCollaboration"><see cref="DocumentCollaboration"/> to check permissions of.</param>
        /// <param name="user">The <see cref="User"/> to check for.</param>
        /// <returns>Boolean value as to whether the user can view the history of a <see cref="DocumentCollaboration"/>.</returns>
        public static bool UserCanViewCollaborationHistory(this DocumentCollaboration documentCollaboration, User user)
        {
            return UserIsInCollaborationGroup(user, documentCollaboration) || documentCollaboration.UserIsPartOfCollaboration(user);
        }

        /// <summary>
        /// Return a boolean value as to whether the <see cref="User"/> is part of a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaboration">Collaboration to determine whether the <see cref="User"/> is part of.</param>
        /// <param name="user">The <see cref="User"/> to check for.</param>
        /// <returns>Boolean value as to whether the <see cref="User"/> is part of a <see cref="DocumentCollaboration"/>.</returns>
        public static bool UserIsPartOfCollaboration(this DocumentCollaboration collaboration, User user)
        {
            var userId = user.Id;
            return collaboration.Collaborators.Any(collaborator => collaborator.User.Id == userId)
                || collaboration.OriginatorUser.Id == userId;
        }

        /// <summary>
        /// Return a boolean value as to whether the <see cref="User"/> is part of a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check for.</param>
        /// <param name="collaboration">Collaboration to determine whether the user is in the <see cref="DocumentCollaboration"/>'s group.</param>
        /// <returns>
        /// Boolean value as to whether the <see cref="User"/> is included within the <see cref="DocumentCollaboration"/>'s group.
        /// </returns>
        /// <remarks>
        /// If the document is an <see cref="ImsDocument"/>, then a check is performed to see if the user is a member of a NATO Support Staff.
        /// </remarks>
        private static bool UserIsInCollaborationGroup(User user, DocumentCollaboration collaboration)
        {
            var isInCollaborationGroup = false;
            if (collaboration.Revision.Document is ImsDocument)
            {
                isInCollaborationGroup = user.IsNatoSupportStaff();
            }
            else if (collaboration.Revision.Document is GeneralDocument)
            {
                var document = collaboration.Revision.Document as GeneralDocument;
                var group = document.Group;
                isInCollaborationGroup = user.GetActiveGroups().Contains(group);
            }
            else if (collaboration.Revision.Document is CapabilityTeamDocument)
            {
                var group = collaboration.Revision.Meeting.Group;
                isInCollaborationGroup = user.GetActiveGroups().Contains(group);
            }

            return isInCollaborationGroup;
        }
    }
}
