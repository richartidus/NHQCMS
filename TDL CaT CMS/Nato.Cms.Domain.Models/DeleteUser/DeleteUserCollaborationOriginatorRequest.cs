using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The request object with details of all the <see cref="DocumentCollaboration"/>s where the <see cref="User"/> is the <see cref="DocumentCollaboration.OriginatorUser"/>.
    /// </summary>
    public class DeleteUserCollaborationOriginatorRequest : IDeleteUserRequest
    {
        /// <summary>
        /// Gets or sets the <see cref="DocumentCollaboration"/>s where the <see cref="User"/> is the <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        public IEnumerable<DocumentCollaboration> Collaborations { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public bool CanBeDeleted
        {
            get
            {
                return Collaborations == null
                    || Collaborations.Count() == 0;
            }
        }

        /// <summary>
        /// Gets the delete user request type.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.CollaborationOriginator;
    }
}
