using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The Request object with details of all the <see cref="Branch"/>(s) where the <see cref="User"/> is the <see cref="Branch.BranchHead"/>.
    /// </summary>
    public class DeleteUserHeadOfBranchRequest : IDeleteUserRequest
    {
        /// <summary>
        /// Gets or sets the <see cref="Branch"/>s where the <see cref="User"/> is the <see cref="Branch.BranchHead"/>.
        /// </summary>
        public IEnumerable<Branch> Branches { get; set; }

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
                return Branches == null
                    || Branches.Count() == 0;
            }
        }

        /// <summary>
        /// Gets the delete user request type.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.HeadOfBranch;
    }
}
