using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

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
        /// Method for setting the <see cref="DeleteUserHeadOfBranchRequest"/> to initialize the <see cref="DeleteUserHeadOfBranchViewModel"/>.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserHeadOfBranchRequest"/> to initialize the <see cref="DeleteUserHeadOfBranchViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserHeadOfBranchViewModelBuilder SetDomainModel(
            DeleteUserHeadOfBranchRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserHeadOfBranchViewModel"/>
        /// </summary>
        /// <returns>The built <see cref="DeleteUserHeadOfBranchViewModel"/></returns>
        DeleteUserHeadOfBranchViewModel Build();
    }
}