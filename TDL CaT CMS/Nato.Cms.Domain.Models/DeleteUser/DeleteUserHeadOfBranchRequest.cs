using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The Request object with details of all the <see cref="Branch"/>(s) where the <see cref="User"/> is the <see cref="Branch.BranchHead"/>.
    /// </summary>
    public class DeleteUserHeadOfBranchRequest : BaseDeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchRequest"/> class.
        /// </summary>
        public DeleteUserHeadOfBranchRequest()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Branch"/>s where the <see cref="User"/> is the <see cref="Branch.BranchHead"/>.
        /// </summary>
        public IEnumerable<Branch> BranchesUserIsHeadOf { get; set; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public override bool IsValid
        {
            get
            {
                return BranchesUserIsHeadOf == null
                    || BranchesUserIsHeadOf.Count() == 0;
            }
        }
    }
}
