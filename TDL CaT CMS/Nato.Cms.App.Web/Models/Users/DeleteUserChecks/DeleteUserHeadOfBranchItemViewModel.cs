using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="Branch"/> that the <see cref="User"/> being deleted is a <see cref="Branch.BranchHead"/> of.
    /// </summary>
    public class DeleteUserHeadOfBranchItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchItemViewModel"/> class.
        /// </summary>
        /// <param name="branch">The <see cref="Branch"/> to initialize the <see cref="DeleteUserHeadOfBranchItemViewModel"/> with.</param>
        public DeleteUserHeadOfBranchItemViewModel(Branch branch)
        {
            branch.EnsureNotNull(nameof(branch));

            BranchId = branch.Id;
            BranchName = branch.Name;
            HeadOfBranchFullName = branch.BranchHead.DisplayName;

        }

        /// <summary>
        /// Gets the Id of the <see cref="Branch"/>.
        /// </summary>
        [Required]
        public int? BranchId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Branch"/>.
        /// </summary>
        public string BranchName { get; private set; }

        /// <summary>
        /// Gets the name of the <see cref="Branch.BranchHead"/>.
        /// </summary>
        public string HeadOfBranchFullName { get; private set; }

    }
}