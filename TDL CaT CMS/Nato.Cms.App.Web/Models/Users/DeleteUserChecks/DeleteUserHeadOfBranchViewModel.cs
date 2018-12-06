using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;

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
        /// <param name="deleteUserHeadOfBranchRequest">The domain level model to initialize the view model with.</param>
        public DeleteUserHeadOfBranchViewModel(DeleteUserHeadOfBranchRequest deleteUserHeadOfBranchRequest)
        {
            if (deleteUserHeadOfBranchRequest == null)
            {
                throw new ArgumentNullException(nameof(deleteUserHeadOfBranchRequest), "Cannot be null");
            }

            Branches = deleteUserHeadOfBranchRequest.BranchesUserIsHeadOf
                .Select(branch => new DeleteUserHeadOfBranchItemViewModel(branch));
            UserId = deleteUserHeadOfBranchRequest.User.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserHeadOfBranchViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the branches that the <see cref="User"/> is the head of.
        /// </summary>
        public IEnumerable<DeleteUserHeadOfBranchItemViewModel> Branches { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is a head of any branch.
        /// </summary>
        /// <returns>Value indicating whether the <see cref="User"/> is a head of any branch</returns>
        public override bool RequiresAction => Branches != null
                    && Branches.Any();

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