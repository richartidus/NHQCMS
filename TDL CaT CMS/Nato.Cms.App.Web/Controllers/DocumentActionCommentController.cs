using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders.Comment;
using Nato.Cms.App.Web.Models.Comment;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with <see cref="DocumentActionComment"/>.
    /// </summary>
    public class DocumentActionCommentController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="DocumentActionComment"/> entities.
        /// </summary>
        private readonly IDocumentActionCommentService _documentActionCommentService;

        /// <summary>
        /// Factory for getting permission service.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Service for interaction with <see cref="Notification"/> entities.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Service for interaction with <see cref="IUserService"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// <see cref="DocumentActionCommentViewModelBuilder"/> for building <see cref="DocumentActionCommentViewModel"/>s.
        /// </summary>
        private DocumentActionCommentViewModelBuilder _documentActionCommentViewModelBuilder;

        /// <summary>
        /// <see cref="DocumentActionCommentDomainModelBuilder"/> for building a <see cref="DocumentActionComment"/>.
        /// </summary>
        private DocumentActionCommentDomainModelBuilder _documentActionCommentDomainModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionCommentController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="documentActionCommentService">Service for interaction with <see cref="DocumentActionComment"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="notificationService">Service for interaction with <see cref="Notification"/> entities.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        /// <param name="permissionChecker">Permission checker.</param>
        /// <param name="documentRevisionService">Service for interaction with <see cref="Revision"/> entities.</param>
        public DocumentActionCommentController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentActionCommentService documentActionCommentService,
            IImsDocumentService imsDocumentService,
            INotificationService notificationService,
            IUserService userService,
            IPermissionChecker permissionChecker,
            IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _documentActionCommentService = documentActionCommentService
                ?? throw new ArgumentNullException(nameof(documentActionCommentService), "Cannot be null.");
            _documentActionCommentViewModelBuilder = new DocumentActionCommentViewModelBuilder(documentActionCommentService, imsDocumentService);
            _documentActionCommentDomainModelBuilder = new DocumentActionCommentDomainModelBuilder(imsDocumentService);
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null.");
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(unitOfWork, permissionChecker, documentRevisionService);
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null.");
        }

        /// <summary>
        /// Method for getting the Document Comment modal.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to get all the <see cref="DocumentActionComment"/>s for.</param>
        /// <returns>The comment modal.</returns>
        [HttpGet]
        public ActionResult CommentModal(int documentId)
        {
            var returnResult = default(ActionResult);

            var viewModel = _documentActionCommentViewModelBuilder
                .GetComments(documentId)
                .Build();

            returnResult = PartialView("_CommentModal", viewModel);

            return returnResult;
        }

        /// <summary>
        /// Method for posting a new <see cref="DocumentActionComment"/> to the database.
        /// </summary>
        /// <param name="model">The <see cref="CommentViewModel"/> to build the <see cref="DocumentActionComment"/> with.</param>
        /// <returns>Default <see cref="ActionResult"/>.</returns>
        [HttpPost]
        public ActionResult AddComment(CommentViewModel model)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = _documentActionCommentDomainModelBuilder
                        .SetViewModel(model)
                        .SetAuthor(GetCurrentUser())
                        .Build();
                    _documentActionCommentService.Save(domainModel);
                    NotifyNewComment(domainModel);
                }
                catch (ModelInvalidException ex)
                {
                    Response.StatusCode = 400;
                }
            }

            return returnResult;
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
        /// <returns>A <see cref="List{User}"/> to notify.</returns>
        /// <remarks>
        /// Using the same permission checking logic as document viewing permissions.
        /// </remarks>
        private List<User> GetUsersToNotify(DocumentActionComment comment)
        {
            // Get all users with at least 1 account (excluding the comment author).
            var users = _userService.GetAll()
                .Where(x => x.Accounts.Count >= 1
                && x.Id != comment.Author.Id)
                .ToList()
                .Where(x => x.IsNatoSupportStaff());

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