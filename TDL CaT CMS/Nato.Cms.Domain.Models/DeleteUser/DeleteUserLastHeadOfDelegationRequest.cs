using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The Request object with details of all the <see cref="Group"/>(s) where the <see cref="User"/> is the last head of delegation of.
    /// </summary>
    public class DeleteUserLastHeadOfDelegationRequest : BaseDeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastHeadOfDelegationRequest"/> class.
        /// </summary>
        public DeleteUserLastHeadOfDelegationRequest()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Group"/>s where the <see cref="User"/> is the last head of delegation.
        /// </summary>
        public IEnumerable<Group> Groups { get; set; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                return Groups == null
                    || Groups.Count() == 0;
            }
        }
    }
}
