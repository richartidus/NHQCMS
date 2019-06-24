using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for <see cref="AssignNewGlobalRoleHolderViewModelBuilder"/>.
    /// </summary>
    public interface IAssignNewGlobalRoleHolderViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="AssignNewUserContext"/>.
        /// </summary>
        /// <param name="context">The context in which to build the <see cref="AssignNewUserViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        IAssignNewGlobalRoleHolderViewModelBuilder SetBuildContext(AssignNewUserContext context);

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        IAssignNewGlobalRoleHolderViewModelBuilder SetUserBeingDeleted(User user);

        /// <summary>
        /// Builds the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="AssignNewUserViewModel"/>.</returns>
        AssignNewUserViewModel Build();
    }
}