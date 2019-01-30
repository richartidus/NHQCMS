using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.UserSessionService.Interfaces;

namespace Nato.Cms.Domain.Services.UserSessionService
{
    /// <summary>
    /// Service for interaction with <see cref="UserSession"/> entities.
    /// </summary>
    public class UserSessionService : BaseDbEntityService<UserSession>, IUserSessionService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserSessionService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public UserSessionService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes <see cref="UserService"/> with given Id.
        /// </summary>
        /// <param name="sessionId">Id of the <see cref="UserService"/> to delete.</param>
        public void Delete(int sessionId)
        {
            var repository = UnitOfWork.GetRepository<UserSession>();
            repository.Delete(sessionId);
        }

        /// <summary>
        /// Deletes all <see cref="UserService"/>s for given <see cref="User"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to delete all <see cref="UserSession"/>s for.</param>
        public void DeleteAllForUser(User user)
        {
            var repository = UnitOfWork.GetRepository<UserSession>();
            var userSessionsToDelete = repository.UnderlyingDbSet()
                .Where(userSession => userSession.User.Id == user.Id)
                .ToList();
            foreach (var userSession in userSessionsToDelete)
            {
                repository.Delete(userSession.Id);
            }
        }
    }
}
