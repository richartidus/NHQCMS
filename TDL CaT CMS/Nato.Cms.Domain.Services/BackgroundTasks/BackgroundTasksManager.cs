using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <inheritdoc/>
    public class BackgroundTasksManager : IBackgroundTasksManager
    {
        /// <summary>
        /// Service for interaction with <see cref="UserBackgroundTask"/> entities.
        /// </summary>
        private readonly IUserBackgroundTaskService _userBackgroundTaskService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BackgroundTasksManager"/> class.
        /// </summary>
        /// <param name="userBackgroundTaskService">The injected <see cref="IUserBackgroundTaskService"/> Service.</param>
        public BackgroundTasksManager(IUserBackgroundTaskService userBackgroundTaskService)
        {
            _userBackgroundTaskService = userBackgroundTaskService;
        }

        /// <inheritdoc/>
        public void ManageTasksForDocumentCheckIn(User user, Document document)
        {
            _userBackgroundTaskService.TryUpdateCheckedInDocument(user, document);
        }

        /// <inheritdoc/>
        public void ManageTasksForDocumentCheckOut(User user, Document document)
        {
            _userBackgroundTaskService.TryUpdateCheckedOutDocument(user, document);
        }
    }
}
