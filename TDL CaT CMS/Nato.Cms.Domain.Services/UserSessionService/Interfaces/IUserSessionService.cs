using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.UserSessionService.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="UserSessionService"/>.
    /// </summary>
    public interface IUserSessionService : IBaseDbEntityService<UserSession>
    {
        /// <summary>
        /// Deletes <see cref="UserService"/> with given Id.
        /// </summary>
        /// <param name="sessionId">Id of the <see cref="UserService"/> to delete.</param>
        void Delete(int sessionId);

        /// <summary>
        /// Deletes all <see cref="UserService"/>s for given <see cref="User"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to delete all <see cref="UserSession"/>s for.</param>
        void DeleteAllForUser(User user);
    }
}
