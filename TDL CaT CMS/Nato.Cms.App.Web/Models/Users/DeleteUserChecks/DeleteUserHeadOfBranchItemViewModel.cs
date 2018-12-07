using System;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using BranchEntity = Nato.Cms.Domain.Models.Branch;
namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single branch that the <see cref="User"/> being deletedd is a head of.
    /// </summary>
    public class DeleteUserHeadOfBranchItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchItemViewModel"/> class.
        /// </summary>
        /// <param name="branch">The branch to initialize the view model with.</param>
        public DeleteUserHeadOfBranchItemViewModel(BranchEntity branch)
        {
            if (branch == null)
            {
                throw new ArgumentNullException(nameof(branch), "Cannot be null");
            }

            BranchId = branch.Id;
            BranchName = branch.Name;
            HeadOfBranchFullName = branch.BranchHead.DisplayName;

        }

        /// <summary>
        /// Gets the Id of the branch.
        /// </summary>
        public int? BranchId { get; private set; }

        /// <summary>
        /// Gets the Name of the branch
        /// </summary>
        public string BranchName { get; private set; }

        /// <summary>
        /// Gets the full name of the head of the branch
        /// </summary>
        public string HeadOfBranchFullName { get; private set; }

    }
}