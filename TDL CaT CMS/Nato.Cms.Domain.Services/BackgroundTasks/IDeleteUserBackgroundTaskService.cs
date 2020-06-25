using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using System.Collections.Generic;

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
        void TryStartBackgroundTask(int ownerId, int userPendingDeletionId);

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

        /// <summary>
        /// Gets the background task initiating <see cref="User"/> for a <see cref="User"/> pending deletion.
        /// </summary>
        /// <param name="user">The <see cref="User"/> who is pending deletion <see cref="Document"/>.</param>
        /// <returns>A <see cref="User"/></returns>
        DeleteUserBackgroundTask GetBackgroundTaskForUserPendingDeletion(User user);

        /// <summary>
        /// Gets a boolean indicating if an active <see cref="DeleteUserBackgroundTask"/> exists for a <see cref="User"/> pending deletion.
        /// </summary>
        /// <param name="user">The <see cref="User"/> who is pending deletion <see cref="Document"/>.</param>
        /// <returns>A <see cref="bool"/></returns>
        bool HasActiveBackgroundTask(User user);

        /// <summary>
        /// Completes a background task if one exists for a <see cref="User"/> pending deletion.
        /// </summary>
        /// <param name="user">The <see cref="User"/> who is pending deletion <see cref="Document"/>.</param>
        void TryStopBackgroundTask(User user);
    }
}
