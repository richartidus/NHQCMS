using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.BackgroundTasks.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using System.Linq;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <inheritdoc/>
    public class DeleteUserBackgroundTaskService : BaseDbEntityService<DeleteUserBackgroundTask>, IDeleteUserBackgroundTaskService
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
        /// Pipeline to the <see cref="IDeleteUserDocumentCheckedOutRecordService"/>.
        /// </summary>
        private readonly IDeleteUserDocumentCheckedOutRecordService _deleteUserDocumentCheckedOutRecordService;

        /// <summary>
        /// Pipeline to the <see cref="IUserService"/>.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserBackgroundTaskService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        /// <param name="notificationService">Service to use to send notifications.</param>
        /// <param name="documentService">The injected <see cref="IDocumentService"/> Service.</param>
        /// <param name="deleteUserDocumentCheckedOutRecordService">The injected <see cref="IDeleteUserDocumentCheckedOutRecordService"/> Service.</param>
        /// <param name="userService">The injected <see cref="IUserService"/> Service.</param>
        public DeleteUserBackgroundTaskService(
            UnitOfWork unitOfWork,
            INotificationService notificationService,
            IDocumentService documentService,
            IDeleteUserDocumentCheckedOutRecordService deleteUserDocumentCheckedOutRecordService,
            IUserService userService)
            : base(unitOfWork)
        {
            _notificationService = notificationService;
            _documentService = documentService;
            _deleteUserDocumentCheckedOutRecordService = deleteUserDocumentCheckedOutRecordService;
            _userService = userService;
        }

        /// <inheritdoc/>
        public void StartBackgroundTask(int ownerId, int userPendingDeletionId)
        {
            var owner = _userService.Get(ownerId);
            var userPendingDeletion = _userService.Get(userPendingDeletionId);
            var existingTasks = GetAll().Where(t =>
                t.BackgroundTaskState == BackgroundTaskState.InProgress
                && t.UserPendingDeletion.Id == userPendingDeletionId);

            if (existingTasks.Count() > 0)
            {
                throw new DeleteUserBackgroundTaskInProgressException(
                    string.Format("A Background Task is in progress for '{0} {1}'.", userPendingDeletion.FirstName, userPendingDeletion.LastName));
            }
            else
            {
                var backgroundTask = new DeleteUserBackgroundTask
                {
                    Owner = owner,
                    UserPendingDeletion = userPendingDeletion,
                    BackgroundTaskState = BackgroundTaskState.InProgress
                };

                Save(backgroundTask);

                backgroundTask.CheckedOutDocuments.AddRange(
                    _documentService.GetCheckedOutDocumentsForUser(userPendingDeletion).Select(document =>
                        GetCheckedOutDocumentForUserPendingDeletion(backgroundTask, document)));

                _notificationService.SendNotification(
                    owner,
                    Notification.Categories.Action,
                    $"Pre user deletion checks for documents checked out to {userPendingDeletion.FirstName} {userPendingDeletion.LastName} have completed.",
                    "User",
                    "Update",
                    userPendingDeletionId);

                backgroundTask.BackgroundTaskState = BackgroundTaskState.Waiting;

                Save(backgroundTask);
            }
        }

        /// <inheritdoc/>
        public void Stop(User userPendingDeletion)
        {
        }

        /// <inheritdoc/>
        public void ForceCheckout(User user)
        {
        }

        /// <inheritdoc/>
        public void TryUpdateCheckedInDocument(User user, Document document)
        {
            var backgroundTask = GetAll().Where(t =>
                (t.BackgroundTaskState == BackgroundTaskState.InProgress || t.BackgroundTaskState == BackgroundTaskState.Waiting)
                && t.UserPendingDeletion.Id == user.Id).FirstOrDefault();

            var checkedOutDocumentRecord = backgroundTask.CheckedOutDocuments.Where(d => d.CheckedOutDocument.Id == document.Id).FirstOrDefault();

            if (checkedOutDocumentRecord != null)
            {
                _deleteUserDocumentCheckedOutRecordService.Delete(checkedOutDocumentRecord.Id);
            }
        }

        /// <inheritdoc/>
        public void TryUpdateCheckedOutDocument(User user, Document document)
        {
            var backgroundTask = GetAll().Where(t =>
                (t.BackgroundTaskState == BackgroundTaskState.InProgress || t.BackgroundTaskState == BackgroundTaskState.Waiting)
                && t.UserPendingDeletion.Id == user.Id).FirstOrDefault();

            var checkedOutDocumentRecord = backgroundTask.CheckedOutDocuments.Where(d => d.CheckedOutDocument.Id == document.Id).FirstOrDefault();

            if (checkedOutDocumentRecord == null)
            {
                var newCheckedOutDocumentRecord = new DeleteUserDocumentCheckedOutRecord
                {
                    DeleteUserBackgroundTask = backgroundTask,
                    CheckedOutDocument = document
                };

                _deleteUserDocumentCheckedOutRecordService.Save(newCheckedOutDocumentRecord);
            }
        }

        private DeleteUserDocumentCheckedOutRecord GetCheckedOutDocumentForUserPendingDeletion(DeleteUserBackgroundTask backgroundTask, Document checkedOutDocument)
        {
            var deleteUserDocumentCheckedOutRecord = new DeleteUserDocumentCheckedOutRecord
            {
                DeleteUserBackgroundTask = backgroundTask,
                CheckedOutDocument = checkedOutDocument
            };

            _deleteUserDocumentCheckedOutRecordService.Save(deleteUserDocumentCheckedOutRecord);
            return deleteUserDocumentCheckedOutRecord;
        }
    }
}
