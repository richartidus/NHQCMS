using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <summary>
    /// Defines a service for managing <see cref="DeleteUserBackgroundTask"/> entities.
    /// </summary>
    public interface IDeleteUserBackgroundTaskService : IBaseDbEntityService<DeleteUserBackgroundTask>
    {
        /// <summary>
        /// Begins the background task.
        /// </summary>
        /// <param name="ownerId">The identifier for the user who has started the background task</param>
        /// <param name="userPendingDeletionId">The identifier for the user who the background task is running against</param>
        void Start(int ownerId, int userPendingDeletionId);

        /// <summary>
        /// Stops the background task.
        /// </summary>
        /// <param name="userPendingDeletion">The user who the background task is running against</param>
        void Stop(User userPendingDeletion);

        /// <summary>
        /// Attempts to forces check-in of any documents checked out to a <see cref="User"/>.
        /// </summary>
        /// <param name="user">The user who may have documents checked out</param>
        void ForceCheckout(User user);
    }
}
