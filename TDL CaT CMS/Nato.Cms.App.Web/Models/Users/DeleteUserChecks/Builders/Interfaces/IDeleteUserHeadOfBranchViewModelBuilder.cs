using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

/// <summary>
/// Interface for the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/>.
/// </summary>
namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserHeadOfBranchViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user"> The <see cref="User"/> to build the <see cref="DeleteUserHeadOfBranchViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserHeadOfBranchViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserHeadOfBranchRequest"/> to build the view <see cref="DeleteUserHeadOfBranchViewModel"/>.
        /// </summary>
        /// <param name="deleteUserHeadOfBranchRequest">The domain model.</param>
        /// <returns>This builder.</returns>
        IDeleteUserHeadOfBranchViewModelBuilder SetDomainModel(
            DeleteUserHeadOfBranchRequest deleteUserHeadOfBranchRequest);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserHeadOfBranchViewModel"/>
        /// </summary>
        /// <returns>The built <see cref="DeleteUserHeadOfBranchViewModel"/></returns>
        DeleteUserHeadOfBranchViewModel Build();
    }
}