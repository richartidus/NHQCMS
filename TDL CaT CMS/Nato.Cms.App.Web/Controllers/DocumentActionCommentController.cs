using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders.DocumentActionComments;
using Nato.Cms.App.Web.Models.DocumentActionComments;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService.Documents;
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
        /// Service for interaction with <see cref="IImsDocumentService"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Service to check the permissions between the current user and a document.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionCommentController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="documentActionCommentService">Service for interaction with <see cref="DocumentActionComment"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="documentPermissionServiceFactory">Service to check the permissions between the current user and a document.</param>
        public DocumentActionCommentController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentActionCommentService documentActionCommentService,
            IImsDocumentService imsDocumentService,
            DocumentPermissionServiceFactory documentPermissionServiceFactory)
            : base(logger, unitOfWork)
        {
            _documentActionCommentService = documentActionCommentService
                ?? throw new ArgumentNullException(nameof(documentActionCommentService), "Cannot be null.");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null.");
            _documentPermissionServiceFactory = documentPermissionServiceFactory
                ?? throw new ArgumentNullException(nameof(documentPermissionServiceFactory), "Cannot be null.");
        }

        /// <summary>
        /// Method for getting the Document Comment modal.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to get all the <see cref="DocumentActionComment"/>s for.</param>
        /// <returns>The comment modal.</returns>
        [HttpGet]
        public ActionResult CommentModal(int documentId)
        {
            var document = _imsDocumentService.Get(documentId);

            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(document, GetCurrentUser());
            documentPermissionService.RequireViewDocumentPermission(document);

            var viewModel = new DocumentActionCommentViewModelBuilder()
                .SetDocument(document)
                .Build();

            return PartialView("_CommentModal", viewModel);
        }

        /// <summary>
        /// Method for posting a new <see cref="DocumentActionComment"/> to the database.
        /// </summary>
        /// <param name="model">The <see cref="CommentViewModel"/> to build the <see cref="DocumentActionComment"/> with.</param>
        /// <returns>Default <see cref="ActionResult"/>.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddComment(CommentViewModel model)
        {
            var returnResult = default(ActionResult);

            ValidateViewModel(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUser = GetCurrentUser();

                    var requestedDocument = _imsDocumentService.Get(model.DocumentId.Value);
                    var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(requestedDocument, currentUser);
                    documentPermissionService.RequireViewDocumentPermission(requestedDocument);

                    var domainModel = new DocumentActionCommentDomainModelBuilder(_imsDocumentService)
                        .SetViewModel(model)
                        .SetAuthor(currentUser)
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

            if (documentToValidate.EndOfCommentOrSilence <= DateTimeOffset.UtcNow)
            {
                throw new ModelInvalidException("Comment Period / Silence Procedure", "The document has passed its Comment Period / Silence Procedure end date.");
            }
        }
    }
}
