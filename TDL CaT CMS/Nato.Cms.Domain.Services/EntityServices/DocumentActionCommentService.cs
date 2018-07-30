using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="DocumentActionComment"/> entities.
    /// </summary>
    public class DocumentActionCommentService : BaseDbEntityService<DocumentActionComment>, IDocumentActionCommentService
    {
        /// <summary>
        /// Service for interaction with <see cref="Notification"/> entities.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Service for interaction with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Factory for generating a permission service.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionCommentService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="notificationService">Service for interaction with <see cref="Notification"/> entities.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        /// <param name="permissionChecker">Permission checker.</param>
        /// <param name="documentRevisionService">Service for interaction with <see cref="Revision"/> entities.</param>
        public DocumentActionCommentService(
            UnitOfWork unitOfWork,
            INotificationService notificationService,
            IUserService userService,
            IPermissionChecker permissionChecker,
            IDocumentRevisionService documentRevisionService)
            : base(unitOfWork)
        {
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null");
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null.");
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(unitOfWork, permissionChecker, documentRevisionService);
        }

        /// <summary>
        /// Overriding save method to include notification logic.
        /// </summary>
        /// <param name="entityToSave">The <see cref="DocumentActionComment"/> to save to the database.</param>
        public override void Save(DocumentActionComment entityToSave)
        {
            base.Save(entityToSave);
            NotifyNewComment(entityToSave);
        }

        /// <summary>
        /// Gets the <see cref="DocumentActionComment"/>s for the given <see cref="ImsDocument"/> Id.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to get all the <see cref="DocumentActionComment"/>s from.</param>
        /// <returns>The <see cref="DocumentActionComment"/>s for the given <see cref="ImsDocument"/>.</returns>
        public List<DocumentActionComment> GetComments(int documentId)
        {
            return GetAll()
                .Where(x => x.Document.Id == documentId)
                .ToList();
        }

        /// <summary>
        /// Method for notifying all of the <see cref="User"/>s who can view the <see cref="ImsDocument"/> that there is a new <see cref="DocumentActionComment"/>.
        /// </summary>
        /// <param name="comment">The <see cref="DocumentActionComment"/> to notify the <see cref="User"/>s about.</param>
        private void NotifyNewComment(DocumentActionComment comment)
        {
            var usersToNotify = GetUsersToNotify(comment);

            var notificationMessage = string.Format(
                "{0} has posted a comment on document: {1}-{2}.",
                comment.Author.DisplayName,
                comment.Document.DocumentNumber,
                comment.Document.Title);

            foreach (var user in usersToNotify)
            {
                _notificationService
                    .SendNotification(
                    user,
                    comment.Document.Group,
                    Notification.Categories.Information,
                    notificationMessage,
                    "Documents",
                    "Document",
                    comment.Document.Id);
            }
        }

        /// <summary>
        /// Method for getting all the of <see cref="User"/>s to notify of the new <see cref="DocumentActionComment"/>.
        /// </summary>
        /// <param name="comment">The <see cref="DocumentActionComment"/> to notify <see cref="User"/>s of.</param>
        /// <returns>A list of <see cref="User"/>s to notify.</returns>
        /// <remarks>
        /// Using the same permission checking logic as document viewing permissions.
        /// </remarks>
        private List<User> GetUsersToNotify(DocumentActionComment comment)
        {
            // Get all users with at least 1 account (excluding the comment author).
            var users = _userService
                .GetValidUsers()
                .Where(user => user.Id != comment.Author.Id)
                .ToList()
                .Where(user => user.IsNatoSupportStaff());

            var usersToNotify = new List<User>();

            foreach (var user in users)
            {
                var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(comment.Document, user);
                try
                {
                    documentPermissionService.RequireViewDocumentPermission(comment.Document);
                    usersToNotify.Add(user);
                }
                catch (MissingPermissionException)
                {
                    // Caught if user cannot view document.
                }
            }

            return usersToNotify;
        }
    }
}
