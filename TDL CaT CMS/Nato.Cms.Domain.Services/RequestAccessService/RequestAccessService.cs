using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Linq;

namespace Nato.Cms.Domain.Services.RequestAccessService
{
    /// <summary>
    /// Service for working with the requesting of access to the system.
    /// </summary>
    public class RequestAccessService
    {
        /// <summary>
        /// Unit of work to retrieve entities from.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestAccessService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to retrieve entities from.</param>
        public RequestAccessService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Return a value indicating whether a <see cref="Group"/> of a specific <see cref="Nation"/> has active users (that are not Group Managers).
        /// </summary>
        /// <param name="group">Group to determine whether has active users.</param>
        /// <param name="nation">Nation to determine whether has active users.</param>
        /// <returns>Boolean value indicating whether a <see cref="Group"> has active users.</see>/></returns>
        public bool GroupHasUsersExcludingGroupManagers(Group group, Nation nation)
        {
            bool groupHasUsers = false;
            if (group != null && nation != null)
            {
                groupHasUsers = _unitOfWork.GetRepository<Account>()
                  .Get(account => account.Group.Id == group.Id)
                  .Where(account => account.User.Nationality.Id == nation.Id)
                  .Where(account => account.Status == Account.AccountStatus.Activated)
                  .Where(account => account.Role != Role.GroupManager)
                  .Any();
            }

            return groupHasUsers;
        }

        /// <summary>
        /// Return a boolean value indicating whether a <see cref="SupportStaff"/>'s associated <see cref="Group"/>
        /// has a group manager.
        /// </summary>
        /// <param name="supportStaff">Support staff to determine whether has a group manager for.</param>
        /// <returns>Boolean value indicating whether a <see cref="SupportStaff"/>'s associated <see cref="Group"/>
        /// has a group manager.</returns>
        public bool SupportStaffGroupHasGroupManager(SupportStaff supportStaff)
        {
            bool hasGroupManager = false;

            if (supportStaff != null)
            {
                var groupWithSupportStaff = _unitOfWork.GetRepository<Group>()
                    .Get(group => group.SupportStaff.Id == supportStaff.Id)
                    .FirstOrDefault();

                if (groupWithSupportStaff != null)
                {
                    hasGroupManager = _unitOfWork.GetRepository<Account>()
                      .Get(account => account.Group.Id == groupWithSupportStaff.Id)
                      .Where(account => account.Status == Account.AccountStatus.Activated)
                      .Where(account => account.Role == Role.GroupManager)
                      .Any();
                }
            }

            return hasGroupManager;
        }
    }
}
