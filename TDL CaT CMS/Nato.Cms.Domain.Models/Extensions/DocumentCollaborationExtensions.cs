using System.Linq;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Models.Extensions
{
    public static class DocumentCollaborationExtensions
    {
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
    }
}
