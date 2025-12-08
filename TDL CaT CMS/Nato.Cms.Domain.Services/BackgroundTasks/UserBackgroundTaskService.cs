using System.Linq;
using DocumentFormat.OpenXml.Office2010.Word;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <inheritdoc/>
    public class UserBackgroundTaskService : BaseDbEntityService<UserBackgroundTask>, IUserBackgroundTaskService
    {
        /// <summary>
        /// Notification service for sending out notifications to users within the system
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Pipeline to the <see cref="IDocumentService"/>.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// Service for interaction with <see cref="Document.Revisions"/> in the sharepoint.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Pipeline to the <see cref="IUserDocumentCheckedOutRecordService"/>.
        /// </summary>
        private readonly IUserDocumentCheckedOutRecordService _userDocumentCheckedOutRecordService;

        /// <summary>
        /// Pipeline to the <see cref="IUserService"/>.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserBackgroundTaskService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        /// <param name="notificationService">Service to use to send notifications.</param>
        /// <param name="documentService">The injected <see cref="IDocumentService"/> Service.</param>
        /// <param name="documentRevisionService">The injected <see cref="IDocumentRevisionService"/> Service.</param>
        /// <param name="userDocumentCheckedOutRecordService">The injected <see cref="IUserDocumentCheckedOutRecordService"/> Service.</param>
        /// <param name="userService">The injected <see cref="IUserService"/> Service.</param>
        public UserBackgroundTaskService(
            UnitOfWork unitOfWork,
            INotificationService notificationService,
            IDocumentService documentService,
            IDocumentRevisionService documentRevisionService,
            IUserDocumentCheckedOutRecordService userDocumentCheckedOutRecordService,
            IUserService userService)
            : base(unitOfWork)
        {
            _notificationService = notificationService;
            _documentService = documentService;
            _documentRevisionService = documentRevisionService;
            _userDocumentCheckedOutRecordService = userDocumentCheckedOutRecordService;
            _userService = userService;
        }

        /// <inheritdoc/>
        public void TryStartDocumentsCheckedOutTask(int ownerId, int userAwaitingTaskId, bool discardSilently = false)
        {
            var owner = _userService.Get(ownerId);
            var userAwaitingTask = _userService.Get(userAwaitingTaskId);
            var existingTasks = GetAll().Where(t =>
                (t.BackgroundTaskState == BackgroundTaskState.InProgress
                || t.BackgroundTaskState == BackgroundTaskState.Waiting)
                && t.Archived == false && t.UserAwaitingTask.Id == userAwaitingTaskId);

            if (existingTasks.Any() == false)
            {
                var backgroundTask = new UserBackgroundTask
                {
                    Owner = owner,
                    UserAwaitingTask = userAwaitingTask,
                    BackgroundTaskState = BackgroundTaskState.InProgress
                };

                Save(backgroundTask);

                backgroundTask.CheckedOutDocuments.AddRange(
                    _documentService.GetCheckedOutDocumentsForUser(userAwaitingTask).Select(document =>
                        GetCheckedOutDocumentRecordForUserAwaitingTask(backgroundTask, document)));

                if (discardSilently)
                {
                    foreach (var checkedOutDocumentRecord in backgroundTask.CheckedOutDocuments.Where(d => d.Archived == false))
                    {
                        DiscardCheckedOutDocument(checkedOutDocumentRecord);
                    }

                    TryStopBackgroundTask(userAwaitingTask);
                }
                else
                {
                    _notificationService.SendNotification(
                        owner,
                        Notification.Categories.Action,
                        $"Pre user update checks for documents checked out to {userAwaitingTask.LastName}, {userAwaitingTask.FirstName} have completed.",
                        "User",
                        "Update",
                        userAwaitingTaskId);

                    backgroundTask.BackgroundTaskState = BackgroundTaskState.Waiting;
                }

                Save(backgroundTask);
            }
        }

        /// <inheritdoc/>
        public void TryUpdateCheckedInDocument(User user, Document document)
        {
            var backgroundTask = GetAll().Where(t =>
                (t.BackgroundTaskState == BackgroundTaskState.InProgress || t.BackgroundTaskState == BackgroundTaskState.Waiting)
                && t.Archived == false && t.UserAwaitingTask.Id == user.Id).FirstOrDefault();

            if (backgroundTask != null)
            {
                var checkedOutDocumentRecord = backgroundTask.CheckedOutDocuments.Where(d => d.CheckedOutDocument.Id == document.Id && d.Archived == false).FirstOrDefault();

                if (checkedOutDocumentRecord != null)
                {
                    _userDocumentCheckedOutRecordService.Archive(checkedOutDocumentRecord.Id);
                }
            }
        }

        /// <inheritdoc/>
        public void TryUpdateCheckedOutDocument(User user, Document document)
        {
            var backgroundTask = GetAll().Where(t =>
                (t.BackgroundTaskState == BackgroundTaskState.InProgress || t.BackgroundTaskState == BackgroundTaskState.Waiting)
                 && t.Archived == false && t.UserAwaitingTask.Id == user.Id).FirstOrDefault();

            if (backgroundTask != null)
            {
                var checkedOutDocumentRecord = backgroundTask.CheckedOutDocuments.Where(d => d.CheckedOutDocument.Id == document.Id && d.Archived == false).FirstOrDefault();

                if (checkedOutDocumentRecord == null)
                {
                    var newCheckedOutDocumentRecord = new UserDocumentCheckedOutRecord
                    {
                        UserBackgroundTask = backgroundTask,
                        CheckedOutDocument = document
                    };

                    _userDocumentCheckedOutRecordService.Save(newCheckedOutDocumentRecord);
                }
            }
        }

        /// <inheritdoc/>
        public UserBackgroundTask GetBackgroundTaskForUser(User user)
        {
            var backgroundTask = GetAll().Where(t =>
                (t.BackgroundTaskState == BackgroundTaskState.InProgress || t.BackgroundTaskState == BackgroundTaskState.Waiting)
                && t.Archived == false && t.UserAwaitingTask.Id == user.Id).FirstOrDefault();

            // if backgroundTask is null, hangfire hasn't started the job yet
            return backgroundTask;
        }

        /// <inheritdoc/>
        public bool HasActiveBackgroundTask(User user)
        {
            return GetAll().Where(t =>
                (t.BackgroundTaskState == BackgroundTaskState.InProgress || t.BackgroundTaskState == BackgroundTaskState.Waiting)
                && t.Archived == false && t.UserAwaitingTask.Id == user.Id).Any();
        }

        /// <inheritdoc/>
        public void TryStopBackgroundTask(User user)
        {
            var backgroundTask = GetAll().Where(t =>
                (t.BackgroundTaskState == BackgroundTaskState.InProgress || t.BackgroundTaskState == BackgroundTaskState.Waiting)
                && t.Archived == false && t.UserAwaitingTask.Id == user.Id).FirstOrDefault();

            if (backgroundTask != null)
            {
                backgroundTask.BackgroundTaskState = BackgroundTaskState.Completed;
                backgroundTask.Archived = true;
                Save(backgroundTask);
            }
        }

        private UserDocumentCheckedOutRecord GetCheckedOutDocumentRecordForUserAwaitingTask(UserBackgroundTask backgroundTask, Document checkedOutDocument)
        {
            var userDocumentCheckedOutRecord = new UserDocumentCheckedOutRecord
            {
                UserBackgroundTask = backgroundTask,
                CheckedOutDocument = checkedOutDocument
            };

            _userDocumentCheckedOutRecordService.Save(userDocumentCheckedOutRecord);
            return userDocumentCheckedOutRecord;
        }

        private void DiscardCheckedOutDocument(UserDocumentCheckedOutRecord userDocumentCheckedOutRecord)
        {
            var document = _documentService.Get(userDocumentCheckedOutRecord.CheckedOutDocumentId);
            if (_documentRevisionService.DraftCheckedOut(document.GetLatestCreatedRevision()))
            {
                _documentRevisionService.DraftCheckOutForceDiscard(document.GetLatestCreatedRevision());
                _userDocumentCheckedOutRecordService.Archive(userDocumentCheckedOutRecord.Id);
            }
        }
    }
}
