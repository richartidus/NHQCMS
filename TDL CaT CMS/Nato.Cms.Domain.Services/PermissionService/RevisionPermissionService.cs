using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;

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
        private readonly Revision _revision;

        /// <summary>
        /// The user to check revision permissions against.
        /// </summary>
        private readonly User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionPermissionService"/> class.
        /// </summary>
        /// <param name="revision">The revision to check the permissions of.</param>
        /// <param name="user">The user to check the permission of.</param>
        public RevisionPermissionService(Revision revision, User user)
        {
            _revision = revision;
            _user = user;
        }

        /// <summary>
        /// Checks to see if the user the service is for is an active collaborator on the revision.
        /// </summary>
        /// <returns>True if the user is a collaborator, false otherwise.</returns>
        public bool UserIsActiveCollaborator()
        {
            // Check if user is explicitly included in the collaboration.
            var isActiveCollabortor = _revision.ActiveCollaboration != null &&
                   _revision.ActiveCollaboration.Collaborators.Any(
                       collaborator => collaborator.User.Id == _user.Id);

            // Check if user is in the correct group and has the same participating entity as the document originator.
            var isOriginatorOfCollaboration = _revision.ActiveCollaboration != null &&
                _revision.Document.Group.IsActive(_user) &&
                _revision.Document.Originator.Id == _user.GetDocumentOwner(_revision.Document.Group).Id;

            return isActiveCollabortor || isOriginatorOfCollaboration;
        }
    }
}
