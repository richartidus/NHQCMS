using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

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
                groupHasUsers = _unitOfWork
                    .GetRepository<Account>()
                    .Get(account =>
                        account.Group.Id == group.Id
                        && account.User.Nationality.Id == nation.Id
                        && account.Status == AccountStatus.Activated
                        && account.Role != AccountRole.GroupManager)
                    .Any();
            }

            return groupHasUsers;
        }
    }
}
