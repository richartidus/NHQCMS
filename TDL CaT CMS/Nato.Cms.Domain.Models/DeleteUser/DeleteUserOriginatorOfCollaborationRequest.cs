using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The request object with details of all the <see cref="DocumentCollaboration"/>s where the <see cref="User"/> is the <see cref="DocumentCollaboration.OriginatorUser"/>.
    /// </summary>
    public class DeleteUserOriginatorOfCollaborationRequest : BaseDeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserOriginatorOfCollaborationRequest"/> class.
        /// </summary>
        public DeleteUserOriginatorOfCollaborationRequest()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="DocumentCollaboration"/>s where the <see cref="User"/> is the <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        public IEnumerable<DocumentCollaboration> Collaborations { get; set; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                return Collaborations == null
                    || Collaborations.Count() == 0;
            }
        }
    }
}
