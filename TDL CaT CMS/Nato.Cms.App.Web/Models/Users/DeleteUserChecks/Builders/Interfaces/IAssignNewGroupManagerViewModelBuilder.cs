using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="AssignNewGroupManagerViewModelBuilder"/>.
    /// </summary>
    public interface IAssignNewGroupManagerViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        IAssignNewGroupManagerViewModelBuilder SetUserBeingDeleted(User user);

        /// <summary>
        /// Method for setting the <see cref="Group"/> to reassign the <see cref="AccountRole.GroupManager"/> for.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to reassign the <see cref="AccountRole.GroupManager"/> for.</param>
        /// <returns>This builder.</returns>
        IAssignNewGroupManagerViewModelBuilder SetGroup(Group group);

        /// <summary>
        /// Method for building the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="AssignNewUserViewModel"/>.</returns>
        AssignNewUserViewModel Build();
    }
}