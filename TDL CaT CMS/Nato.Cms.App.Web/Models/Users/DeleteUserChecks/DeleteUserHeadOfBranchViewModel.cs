using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - Head of Branch check.
    /// </summary>
    public class DeleteUserHeadOfBranchViewModel : BaseDeleteUserChecksModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchViewModel"/> class.
        /// </summary>
        /// <param name="deleteUserHeadOfBranchRequest">The <see cref="DeleteUserHeadOfBranchRequest"/> to initialize the <see cref="DeleteUserHeadOfBranchViewModel"/> with.</param>
        public DeleteUserHeadOfBranchViewModel(DeleteUserHeadOfBranchRequest deleteUserHeadOfBranchRequest)
        {
            if (deleteUserHeadOfBranchRequest == null)
            {
                throw new ArgumentNullException(nameof(deleteUserHeadOfBranchRequest), "Cannot be null");
            }

            UserId = deleteUserHeadOfBranchRequest.UserId;
            Branches = deleteUserHeadOfBranchRequest.Branches
                .Select(branch => new DeleteUserHeadOfBranchItemViewModel(branch));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserHeadOfBranchViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Branch"/>(s) that the <see cref="User"/> is the <see cref="Branch.BranchHead"/> for.
        /// </summary>
        public IEnumerable<DeleteUserHeadOfBranchItemViewModel> Branches { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is a <see cref="Branch.BranchHead"/>.
        /// </summary>
        /// <returns>Value indicating whether the <see cref="User"/> is a <see cref="Branch.BranchHead"/></returns>
        public override bool CanBeDeleted => Branches == null
                    || Branches.Any() == false;

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        public override int ActionsRequired
        {
            get
            {
                var returnResult = 0;
                if (Branches != null
                    && Branches.Any())
                {
                    returnResult = Branches.Count();
                }

                return returnResult;
            }
        }
    }
}