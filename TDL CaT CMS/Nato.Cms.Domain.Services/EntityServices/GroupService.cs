using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for the interaction with <see cref="Group"/> entities.
    /// </summary>
    public class GroupService : BaseDbEntityService<Group>, IGroupService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GroupService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public GroupService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Activate a <see cref="Group"/> and make a user the <see cref="AccountRole.GroupManager"/> for the group.
        /// </summary>
        /// <param name="user">User to make the <see cref="AccountRole.GroupManager"/> for the group.</param>
        /// <param name="group">Group to activate.</param>
        public void ActivateGroup(User user, Group group)
        {
            user.EnsureNotNull(nameof(user));
            group.EnsureNotNull(nameof(group));

            var account = new Account
            {
                User = user,
                Group = group,
                Role = AccountRole.GroupManager,
                Status = AccountStatus.Activated,
                ReceiveEmailActionNotifications = true,
                ReceiveEmailInformationNotifications = true
            };

            UnitOfWork.GetRepository<Account>().Save(account);
        }

        /// <summary>
        /// Gets an active (unarchived) <see cref="Group"/> from the repository.
        /// </summary>
        /// <param name="id">Data store ID of the entity to retrieve.</param>
        /// <returns>Retrieved entity.</returns>
        public Group GetActiveGroup(int id)
        {
            var activeEntity = UnitOfWork.GetRepository<Group>().Get(id);

            if (activeEntity.Archived)
            {
                throw new EntityNotFoundException(
                    $"Unable to find an un-archived {nameof(Group)} with the ID {id}.");
            }

            return activeEntity;
        }

        /// <summary>
        /// Get all <see cref="Group"/> entities that have their <see cref="DataStoreEntityBase.Archived"/>
        /// property set to true.
        /// </summary>
        /// <returns>All archived groups.</returns>
        public IEnumerable<Group> GetInactiveGroups()
        {
            return Repository.Get(group => group.Archived, true);
        }

        /// <summary>
        /// Gets a list of child <see cref="Group"/>s with a type of <see cref="GroupType.CATLevel"/>.
        /// </summary>
        /// <param name="parentGroup">The parent <see cref="Group"/> to get the children for.</param>
        /// <returns>All child groups with a type of <see cref="GroupType.CATLevel"/>.</returns>
        public IEnumerable<Group> GetChildCapabilityTeams(Group parentGroup)
        {
            if (parentGroup == null)
            {
                throw new ArgumentNullException(nameof(parentGroup));
            }

            return parentGroup.Children.Where(childGroup => childGroup.GroupType == GroupType.CATLevel);
        }
    }
}
