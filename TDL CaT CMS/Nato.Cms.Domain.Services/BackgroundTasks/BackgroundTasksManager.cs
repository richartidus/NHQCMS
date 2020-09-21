using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <inheritdoc/>
    public class BackgroundTasksManager : IBackgroundTasksManager
    {
        /// <summary>
        /// Service for interaction with <see cref="DeleteUserBackgroundTask"/> entities.
        /// </summary>
        private readonly IDeleteUserBackgroundTaskService _deleteUserBackgroundTaskService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BackgroundTasksManager"/> class.
        /// </summary>
        /// <param name="deleteUserBackgroundTaskService">The injected <see cref="IDeleteUserBackgroundTaskService"/> Service.</param>
        public BackgroundTasksManager(IDeleteUserBackgroundTaskService deleteUserBackgroundTaskService)
        {
            _deleteUserBackgroundTaskService = deleteUserBackgroundTaskService;
        }

        /// <inheritdoc/>
        public void ManageTasksForDocumentCheckIn(User user, Document document)
        {
            _deleteUserBackgroundTaskService.TryUpdateCheckedInDocument(user, document);
        }

        /// <inheritdoc/>
        public void ManageTasksForDocumentCheckOut(User user, Document document)
        {
            _deleteUserBackgroundTaskService.TryUpdateCheckedOutDocument(user, document);
        }
    }
}
