using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface service for interaction with <see cref="Group"/> entities.
    /// </summary>
    public interface IGroupService : IBaseDbEntityService<Group>
    {
        /// <summary>
        /// Activate a <see cref="Group"/> and make a user the <see cref="AccountRole.GroupManager"/> for the group.
        /// </summary>
        /// <param name="user">User to make the <see cref="AccountRole.GroupManager"/> for the group.</param>
        /// <param name="group">Group to activate.</param>
        void ActivateGroup(User user, Group group);

        /// <summary>
        /// Gets an active (unarchived) <see cref="Group"/> from the repository.
        /// </summary>
        /// <param name="id">Data store ID of the entity to retrieve.</param>
        /// <returns>Retrieved entity.</returns>
        Group GetActiveGroup(int id);

        /// <summary>
        /// Get all <see cref="Group"/> entities that have their <see cref="DataStoreEntityBase.Archived"/>
        /// property set to true.
        /// </summary>
        /// <returns>All archived groups.</returns>
        IEnumerable<Group> GetInactiveGroups();

        /// <summary>
        /// Gets a list of child <see cref="Group"/>s with a type of <see cref="GroupType.CATLevel"/>.
        /// </summary>
        /// <param name="parentGroup">The parent <see cref="Group"/> to get the children for.</param>
        /// <returns>All child groups with a type of <see cref="GroupType.CATLevel"/>.</returns>
        IEnumerable<Group> GetChildCapabilityTeams(Group parentGroup);
    }
}
