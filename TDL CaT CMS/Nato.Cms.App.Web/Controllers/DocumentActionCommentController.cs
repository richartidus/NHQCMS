using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders.Comment;
using Nato.Cms.App.Web.Models.Comment;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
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
        /// Service for interaction with <see cref="Notification"/> entities.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Service for interaction with <see cref="IUserService"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Service for interaction with <see cref="IImsDocumentService"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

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
        public DocumentActionCommentController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentActionCommentService documentActionCommentService,
            IImsDocumentService imsDocumentService,
            INotificationService notificationService,
            IUserService userService)
            : base(logger, unitOfWork)
        {
            _documentActionCommentService = documentActionCommentService
                ?? throw new ArgumentNullException(nameof(documentActionCommentService), "Cannot be null.");
            _documentActionCommentViewModelBuilder = new DocumentActionCommentViewModelBuilder(documentActionCommentService, imsDocumentService);
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null.");
            _documentActionCommentDomainModelBuilder = new DocumentActionCommentDomainModelBuilder(imsDocumentService);
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null.");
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

            ValidateViewModel(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = _documentActionCommentDomainModelBuilder
                        .SetViewModel(model)
                        .SetAuthor(GetCurrentUser())
                        .Build();
                    _documentActionCommentService.Save(domainModel);
                }
                catch (ModelInvalidException)
                {
                    Response.StatusCode = 400;
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Method for validating every comment before it gets posted.
        /// </summary>
        /// <param name="viewModel">The viewModel to validate.</param>
        private void ValidateViewModel(CommentViewModel viewModel)
        {
            var documentToValidate = _imsDocumentService.Get(viewModel.DocumentId.Value);

            if (documentToValidate.EndOfCommentOrSilence <= DateTime.UtcNow)
            {
                throw new ModelInvalidException("Comment Period / Silence Procedure", "The document has passed its Comment Period / Silence Procedure end date.");
            }

            if (documentToValidate.GetType() != typeof(ImsDocument))
            {
                throw new ModelInvalidException("Document", "Invalid document type.");
            }
        }
    }
}