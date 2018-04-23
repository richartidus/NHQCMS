using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for interaction with an <see cref="AdditionalAccountRoleService"/>.
    /// </summary>
    public interface IAdditionalAccountRoleService : IBaseDbEntityService<AdditionalAccountRole>
    {
        /// <summary>
        /// Retrieve an <see cref="AdditionalAccountRole"/> by its <see cref="AdditionalRole"/> value.
        /// </summary>
        /// <param name="role">The role value to retrieve the <see cref="AdditionalAccountRole"/> with.</param>
        /// <returns>A <see cref="AdditionalAccountRole"/> retrieved by its <see cref="AdditionalRole"/>.</returns>
        AdditionalAccountRole GetRole(AdditionalRole role);

        /// <summary>
        /// Saves the provided <see cref="AdditionalAccountRole"/> to the database.
        /// </summary>
        /// <param name="accountRole">Account role to save.</param>
        /// <param name="group">The <see cref="Group"/> that the role is for.</param>
        void UpdateRoleForUser(AdditionalRole accountRole, Group group, User user);

        /// <summary>
        /// Saves the provided <see cref="AdditionalAccountRole"/> entities to the database.
        /// </summary>
        /// <param name="role">The role the users are saving the role for.</param>
        /// <param name="users">The users to save.</param>
        /// <param name="group">The group the account roles are for.</param>
        void UpdateRoleForUsers(AdditionalRole role, Group group, IEnumerable<User> users);

        /// <summary>
        /// Retrieve the <see cref="User"/> to be assigned to a <see cref="AdditionalAccountRole"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> that the <see cref="User"/> is going to be assigned a <see cref="AdditionalAccountRole"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> that is going to be assigned.</param>
        /// <returns><see cref="User"/> to be assigned to a <see cref="AdditionalAccountRole"/>.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown if the <see cref="User"/> requested is not a member of the <see cref="Group"/>.</exception>
        User GetUserForRole(Group group, int userId);

        /// <summary>
        /// Return the search result for a <see cref="User"/> within a <see cref="Group"/>.
        /// </summary>
        /// <param name="group">Group to find <see cref="User"/> within.</param>
        /// <param name="additionalRole">The role that is being search for.</param>
        /// <param name="searchTerm">The search term to search with.</param>
        /// <returns>The search result using the provided search term.</returns>
        IEnumerable<User> SearchUsersForRole(Group group, AdditionalRole additionalRole, string searchTerm);
    }
}
