using Nato.Cms.Domain.Models;
using BranchEntity = Nato.Cms.Domain.Models.Branch;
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
        AssignNewHeadOfBranchViewModelBuilder SetUserBeingDeleted(User user);

        /// <summary>
        /// Method for setting the document to reassign the originator for.
        /// </summary>
        /// <param name="branch">The branch to reassign the user for.</param>
        /// <returns>This builder.</returns>
        AssignNewHeadOfBranchViewModelBuilder SetBranch(BranchEntity branch);

        /// <summary>
        /// Builds the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="AssignNewUserViewModel"/>.</returns>
        AssignNewUserViewModel Build();
    }
}