using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="AssignNewHeadOfBranchViewModelBuilder"/>
    /// </summary>
    public interface IAssignNewHeadOfBranchViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        IAssignNewHeadOfBranchViewModelBuilder SetUserBeingDeleted(User user);

        /// <summary>
        /// Method for setting the <see cref="Branch"/> to reassign the <see cref="Branch.BranchHead"/> for.
        /// </summary>
        /// <param name="branch">The <see cref="Branch"/> to reassign the <see cref="Branch.BranchHead"/> for.</param>
        /// <returns>This builder.</returns>
        IAssignNewHeadOfBranchViewModelBuilder SetBranch(Branch branch);

        /// <summary>
        /// Builds the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="AssignNewUserViewModel"/>.</returns>
        AssignNewUserViewModel Build();
    }
}