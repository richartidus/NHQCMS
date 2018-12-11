using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The Request object with details of all the <see cref="Branch"/>(s) where the <see cref="User"/> is the <see cref="Branch.BranchHead"/>.
    /// </summary>
    public class DeleteUserLastGroupManagerRequest : BaseDeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerRequest"/> class.
        /// </summary>
        public DeleteUserLastGroupManagerRequest()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Group"/>s where the <see cref="User"/> is the last group manager.
        /// </summary>
        public IEnumerable<Group> GroupsUserIsLastGroupManagerOf { get; set; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public override bool IsValid
        {
            get
            {
                return GroupsUserIsLastGroupManagerOf == null
                    || GroupsUserIsLastGroupManagerOf.Count() == 0;
            }
        }
    }
}
