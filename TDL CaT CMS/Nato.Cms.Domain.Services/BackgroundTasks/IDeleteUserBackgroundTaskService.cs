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
        void StartBackgroundTask(int ownerId, int userPendingDeletionId);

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

        /// <summary>
        /// Where required, modifies the list of checked out documents for a <see cref="User"/> pending deletion.
        /// </summary>
        /// <param name="user">The <see cref="User"/> who may have documents checked out</param>
        /// <param name="document">The <see cref="Document"/> to check in</param>
        void TryUpdateCheckedInDocument(User user, Document document);

        /// <summary>
        /// Where required, modifies the list of checked out documents for a <see cref="User"/> pending deletion.
        /// </summary>
        /// <param name="user">The <see cref="User"/> who is checking out a <see cref="Document"/>.</param>
        /// <param name="document">The <see cref="Document"/> being checked out.</param>
        void TryUpdateCheckedOutDocument(User user, Document document);
    }
}
