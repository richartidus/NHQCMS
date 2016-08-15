using System.Collections.Generic;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for the interaction with <see cref="Group"/> entities.
    /// </summary>
    public class GroupService
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public GroupService(UnitOfWork unitOfWork)
        {
            unitOfWork.EnsureNotNull(nameof(unitOfWork));
            _unitOfWork = unitOfWork;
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
                RecieveEmailNotifications = true
            };

            _unitOfWork.GetRepository<Account>().Save(account);
        }

        /// <summary>
        /// Gets an active (unarchived) <see cref="Group"/> from the repository.
        /// </summary>
        /// <param name="id">Data store ID of the entity to retrieve.</param>
        /// <returns>Retrieved entity.</returns>
        public Group GetActiveGroup(int id)
        {
            var activeEntity = _unitOfWork.GetRepository<Group>().Get(id);

            if (activeEntity.Archived)
            {
                throw new EntityNotFoundException(
                    $"Unable to find an unarchived {nameof(Group)} with the ID {id}.");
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
            return _unitOfWork
                .GetRepository<Group>()
                .Get(group => group.Archived, true);
        }

        /// <summary>
        /// Archives a <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The group to archive.</param>
        /// <param name="archive">True to archive, false to unarchive.</param>
        public void Archive(Group group, bool archive = true)
        {
            _unitOfWork.GetRepository<Group>().Archive(group, archive);
        }
    }
}
