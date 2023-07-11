using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Builders.DocumentActionComments;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.App.Web.ViewConfigurationFactories;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.BackgroundTasks;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.Documents;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Group = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with existing documents.
    /// </summary>
    public class DocumentsController : CmsController
    {
        /// <summary>
        /// Send mail and notifications regarding collaboration
        /// </summary>
        private readonly ICollaborationMailSender _collaborationMailBuilder;

        /// <summary>
        /// Builder for <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Service to check the permissions between the current user and a document.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Service to use when working with documents.
        /// </summary>
        private readonly DocumentsService _documentsService;

        /// <summary>
        /// Helper for handling the selecting of a <see cref="Releasability"/>.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// Service for handling mail messages.
        /// </summary>
        private readonly IMailHandler _mailHandler;

        /// <summary>
        /// Service for generating system URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Service for handling <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// Service for accessing IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoService;

        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Service for interaction with document permissions.
        /// </summary>
        private readonly ImsDocumentPermissionService _imsDocumentPermissionService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocumentViewConfiguration"/> entities.
        /// </summary>
        private readonly IImsDocumentViewConfigurationService _imsDocumentViewConfigurationService;

        /// <summary>
        /// Service for interaction with <see cref="DocumentActionComment"/> entities.
        /// </summary>
        private readonly IDocumentActionCommentService _documentActionCommentService;

        /// <summary>
        /// Service for interaction with <see cref="Notification"/> entities.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Service for managing background tasks.
        /// </summary>
        private readonly IBackgroundTasksManager _backgroundTasksManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentsController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for working with DB data.</param>
        /// <param name="mailHandler">Service to use for sending emails.</param>
        /// <param name="urlService">Service to use for creating URLs to the system.</param>
        /// <param name="notificationService">Service to use for creating notifications.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="groupLogoService">Service to use when working with group logos.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="collaborationMailSender">Service to use to send collaboration mails.</param>
        /// <param name="collaborationService">Service to use to handle <see cref="DocumentCollaboration"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/></param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="imsDocumentPermissionService">Service for interaction with document permissions.</param>
        /// <param name="imsDocumentViewConfigurationService">Service for interaction with <see cref="ImsDocumentViewConfiguration"/> entities.</param>
        /// <param name="documentActionCommentService">Service for interaction with <see cref="DocumentActionComment"/> entities.</param>
        /// <param name="backgroundTasksManager">The injected <see cref="IBackgroundTasksManager"/>.</param>
        public DocumentsController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMailHandler mailHandler,
            IUrlService urlService,
            INotificationService notificationService,
            IImsHeaderLogoFileService imsHeaderLogoService,
            IGroupLogoService groupLogoService,
            IDocumentRevisionService documentRevisionService,
            ICollaborationMailSender collaborationMailSender,
            IDocumentCollaborationService collaborationService,
            IReleasabilityService releasabilityService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder,
            IImsDocumentService imsDocumentService,
            ImsDocumentPermissionService imsDocumentPermissionService,
            IImsDocumentViewConfigurationService imsDocumentViewConfigurationService,
            IDocumentActionCommentService documentActionCommentService,
            IBackgroundTasksManager backgroundTasksManager)
            : base(logger, unitOfWork)
        {
            _mailHandler = mailHandler;
            _urlService = urlService;
            _documentsService = new DocumentsService(
                UnitOfWork,
                Logger,
                imsHeaderLogoService,
                groupLogoService,
                documentRevisionService,
                releasabilityService,
                imsDocumentViewConfigurationService);
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(
                unitOfWork,
                PermissionChecker,
                documentRevisionService);
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null.");
            _collaborationMailBuilder = collaborationMailSender;
            _collaborationService = collaborationService;
            _imsHeaderLogoService = imsHeaderLogoService;
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException(nameof(documentRevisionService), "Cannot be null.");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService));
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder), "Cannot be null.");
            _classificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder), "Cannot be null.");
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null.");
            _imsDocumentPermissionService = imsDocumentPermissionService
                ?? throw new ArgumentNullException(nameof(imsDocumentPermissionService), "Cannot be null.");
            _imsDocumentViewConfigurationService = imsDocumentViewConfigurationService
                ?? throw new ArgumentNullException(nameof(imsDocumentViewConfigurationService), "Cannot be null.");
            _documentActionCommentService = documentActionCommentService
                ?? throw new ArgumentNullException(nameof(documentActionCommentService), "Cannot be null.");
            _backgroundTasksManager = backgroundTasksManager;
        }

        /// <summary>
        /// Form to check a draft in to a document.
        /// </summary>
        /// <param name="id">Database ID of the document to check in to.</param>
        /// <returns>Draft upload view.</returns>
        [HttpGet]
        public ActionResult CheckIn(int id)
        {
            var result = default(ActionResult);

            try
            {
                var documentCheckingInTo = GetRepository<Document>().Get(id);

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(documentCheckingInTo, GetCurrentUser());
                if (!documentPermissionService.CanEditDraft(documentCheckingInTo))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to check in a draft of document ID: " + documentCheckingInTo.Id);
                }

                if (!documentCheckingInTo.HasDraft)
                {
                    throw new RevisionNotFoundException("Document does not contain a draft revision.");
                }

                result = View("CheckIn", new CheckInViewModel(documentCheckingInTo));
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound("Unable to find the requested document to check in to.");
            }
            catch (RevisionNotFoundException)
            {
                result = HttpNotFound("Unable to find a draft revision in the document to check in to.");
            }

            return result;
        }

        /// <summary>
        /// Checks in a draft document.
        /// </summary>
        /// <param name="model">Model containing the draft document to check in.</param>
        /// <returns>Redirect to document with TempData on success, error view otherwise.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckIn(CheckInViewModel model)
        {
            var result = default(ActionResult);

            try
            {
                if (!ModelState.IsValid)
                {
                    throw new ModelStateException();
                }

                var documentCheckingIn = GetRepository<Document>().Get(model.DocumentId);
                model.PopulateInformationProperties(documentCheckingIn);

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(documentCheckingIn, GetCurrentUser());
                if (!documentPermissionService.CanEditDraft(documentCheckingIn))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to check in a draft of document ID: " + documentCheckingIn.Id);
                }

                if (!documentCheckingIn.HasDraft)
                {
                    throw new RevisionNotFoundException("Document does not contain a draft revision.");
                }

                _documentsService.CheckUploadedFile(model.UploadedFile);
                //var currentFile = documentCheckingIn.Draft.DraftFile;
                //var currentFileExtension = currentFile.Type.Extension;
                var fileExtension = Path.GetExtension(model.UploadedFile.FileName);

                /*
                if (currentFile == null || (currentFileExtension.Equals("docx") || currentFileExtension.Equals("pptx") || currentFileExtension.Equals("xlsx")))
                {
                    if (fileExtension.Equals(".doc") || fileExtension.Equals(".ppt") || fileExtension.Equals(".xls"))
                    {
                        throw new InvalidFileTypeException($"Unsupported File Type, please save this file as a {fileExtension}x extension.");
                    }
                }
                */

                var fileType = UnitOfWork.GetRepository<FileType>().GetFileTypeFromFileName(model.UploadedFile.FileName);
                _documentRevisionService.DraftCheckIn(documentCheckingIn.Draft, model.UploadedFile.InputStream, fileType, GetCurrentUser(), "Checked in via the NATO CMS.");
                UnitOfWork.GetRepository<Revision>().Save(documentCheckingIn.Draft);

                NotifyOriginator(documentCheckingIn, CollaborationChangeReason.NewCheckIn);

                _backgroundTasksManager.ManageTasksForDocumentCheckIn(GetCurrentUser(), documentCheckingIn);

                TempData["CheckInSuccess"] = true;
                result = RedirectToAction("Document", new { id = model.DocumentId });
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.FileNotCheckedOutToUser)
                {
                    var errorView = new ErrorAlertView
                    {
                        Title = "Document Not Checked In",
                        Message = "The draft cannot be checked in as it has already been checked in."
                    };
                    result = errorView.ErrorViewResult;
                }
                else if (exception.ServerErrorCode == SharePointErrorCode.CouldNotSyncMetadata)
                {
                    var errorView = new ErrorAlertView
                    {
                        Title = "Document Not Checked In",
                        Message = "The document is not conformant to metadata tags required."
                    };
                    result = errorView.ErrorViewResult;
                }
                else
                {
                    throw;
                }
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound("Unable to find requested entity.");
            }
            catch (RevisionNotFoundException)
            {
                result = HttpNotFound("Unable to find a draft revision in the document to check in to.");
            }
            catch (InvalidFileTypeException exception)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Document Not Checked In",
                    Message = exception.Message
                };
                result = errorView.ErrorViewResult;
            }
            catch (UnauthorizedAccessException exception)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Document Not Checked In",
                    Message = exception.Message
                };
                result = errorView.ErrorViewResult;
            }
            catch (ModelStateException)
            {
                result = View("CheckIn", model);
            }

            return result;
        }

        /// <summary>
        /// Method for getting the Break Silence Modal.
        /// </summary>
        /// <param name="id">The Id of the Docuemnt to break the silence for.</param>
        /// <returns>The break silence modal.</returns>
        [HttpGet]
        [RequireBreakSilencePermission("id", ResolverIdSource.DocumentId)]
        public ActionResult BreakSilenceModal(int id)
        {
            var document = _imsDocumentService.Get(id);
            return PartialView("_BreakSilenceModal", new BreakSilenceViewModel(id));
        }

        /// <summary>
        /// Method for breaking silence on an active Comment Period / Silence Procedure.
        /// </summary>
        /// <param name="viewModel">The view model to get the details of the silence break from.</param>
        /// <returns>Action result.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireBreakSilencePermission("DocumentId", ResolverIdSource.DocumentId)]
        public ActionResult BreakSilence(BreakSilenceViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var document = _imsDocumentService.Get(viewModel.DocumentId.Value);
            var comment = new DocumentActionCommentDomainModelBuilder(_imsDocumentService)
                .SetViewModel(viewModel)
                .SetAuthor(GetCurrentUser())
                .Build();
            _imsDocumentService.BreakSilence(document, comment);
            var notificationMessage = $"Silence has been broken on Document: {document.DocumentNumber}. Reason: {viewModel.Comment}";
            _imsDocumentService.NotifyActionOfficersAndOriginator(document, notificationMessage, GetCurrentUser());

            return returnResult;
        }

        /// <summary>
        /// Method for loading the confirmation modal to close a Comment Period / Silence Procedure.
        /// </summary>
        /// <param name="id">The Id of the <see cref="ImsDocument"/> to end the Comment Period / Silence Procedure for.</param>
        /// <returns>The confirmation modal.</returns>
        [HttpGet]
        public ActionResult CloseCommentPeriodOrSilenceProcedureModal(int id)
        {
            var returnResult = default(ActionResult);
            var document = _imsDocumentService.Get(id);
            if (_imsDocumentPermissionService.CanCloseCommentPeriodOrSilenceProcedure(document, GetCurrentUser()))
            {
                returnResult = PartialView(
                "_CloseCommentPeriodOrSilenceProcedureConfirmationModal",
                new CloseCommentPeriodOrSilenceProcedureConfirmationViewModel(id));
            }
            else
            {
                throw new MissingPermissionException("You do not have permission to close the Comment Period / Silence Procedure on this document.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for closing a Comment Period /Silence procedure.
        /// </summary>
        /// <param name="id">The Id of the document to close the Comment Period / Silence Procedure for.</param>
        /// <returns>View with the document's Comment Period / Silence Procedure.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult CloseCommentPeriodOrSilenceProcedure(int id)
        {
            var returnResult = default(ActionResult);
            var document = _imsDocumentService.Get(id);
            if (_imsDocumentPermissionService.CanCloseCommentPeriodOrSilenceProcedure(document, GetCurrentUser()))
            {
                var actionType = EnumHelper.GetValueDisplayName<ImsDocumentActionType>(document.ActionType);

                _imsDocumentService.CloseCommentPeriodOrSilenceProcedure(document);
                TempData["Message"] = new ProcessViewModelMessage(
                    MessageType.Success,
                    $"Successfully ended {actionType} for Document: {document.DocumentNumber}.");
            }
            else
            {
                throw new MissingPermissionException("You do not have permission to close the Comment Period / Silence Procedure on this document.");
            }

            return returnResult;
        }

        /// <summary>
        /// Display document details.
        /// </summary>
        /// <param name="id">Database ID of the document to show details of.</param>
        /// <returns>View containing document details.</returns>
        [GroupSideBar("id", ResolverIdSource.DocumentId)]
        public ActionResult Document(int id)
        {
            var result = default(ActionResult);
            var requestedDocument = GetRepository<Document>().Get(id);
            var currentUser = GetCurrentUser();

            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(requestedDocument, currentUser);
            documentPermissionService.RequireViewDocumentPermission(requestedDocument);

            var builderFactory = new DocumentViewModelBuilderFactory();
            var builder = builderFactory.GetBuilder(requestedDocument, _documentRevisionService);
            var viewModel = builder.Build(
                _documentRevisionService,
                _collaborationService,
                _imsDocumentService,
                _imsDocumentPermissionService,
                requestedDocument,
                currentUser,
                UnitOfWork);
            viewModel.Paper = requestedDocument.PaperType;
            if (requestedDocument is ImsDocument
                && requestedDocument.GetUnpublishedRevision() != null
                && requestedDocument.GetUnpublishedRevision().DraftFile != null)
            {
                result = View(builder.ViewName, viewModel as ImsDocumentViewModelBase);
            }
            else
            {
                result = View(builder.ViewName, viewModel);
            }

            return result;
        }

        /// <summary>
        /// Checks the draft revision of a document out of SharePoint to the current user.
        /// </summary>
        /// <param name="id">The ID of the document within the database.</param>
        /// <returns>Redirect to Document details page with success message in TempData. Error view otherwise.</returns>
        [HttpGet]
        public ActionResult DraftCheckOut(int id)
        {
            var result = default(ActionResult);

            try
            {
                var documentCheckingOut = GetRepository<Document>().Get(id);

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(documentCheckingOut, GetCurrentUser());
                if (!documentPermissionService.CanEditDraft(documentCheckingOut))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to discard draft of document ID: " + documentCheckingOut.Id);
                }

                var currentUser = GetCurrentUser();

                _documentRevisionService.DraftCheckOut(documentCheckingOut.GetUnpublishedRevision(), currentUser);

                _backgroundTasksManager.ManageTasksForDocumentCheckOut(GetCurrentUser(), documentCheckingOut);

                TempData["CheckOutSuccess"] = true;
                result = RedirectToAction("Document", new { id });
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.FileCheckedOut)
                {
                    var errorView = new ErrorAlertView
                    {
                        Title = "Document Not Checked Out",
                        Message = "The draft cannot be checked out as it has already been checked out."
                    };
                    result = errorView.ErrorViewResult;
                }
                else
                {
                    throw;
                }
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound($"Draft check out - revision with document number {id} could not be found.");
            }
            catch (ReleasabilityException exception)
            {
                Logger.Warn($"Draft check out - could not open revision with document number {id}. Releasability server error: {exception.Message}");

                result = GetDocumentAccessDeniedErrorView().ErrorViewResult;
            }
            catch (RevisionNotFoundException)
            {
                result = HttpNotFound($"Draft check out - revision with document number {id} does not contain a draft revision.");
            }

            return result;
        }

        /// <summary>
        /// Discards a draft checkout for the current user.
        /// </summary>
        /// <param name="id">Database ID of the document to discard the draft checkout of.</param>
        /// <returns>Redirect to documents on success with TempData, or error view on failure.</returns>
        [HttpGet]
        public ActionResult DraftDiscardCheckOut(int id)
        {
            var result = default(ActionResult);

            try
            {
                var documentDiscarding = GetRepository<Document>().Get(id);

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(documentDiscarding, GetCurrentUser());
                if (!documentPermissionService.CanEditDraft(documentDiscarding))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to discard draft of document ID: " + documentDiscarding.Id);
                }

                var currentUser = GetCurrentUser();

                _documentRevisionService.DraftCheckOutDiscard(documentDiscarding.GetUnpublishedRevision(), currentUser);

                NotifyOriginator(documentDiscarding, CollaborationChangeReason.CheckOutDiscarded);

                TempData["DiscardCheckOutSuccess"] = true;
                result = RedirectToAction("Document", new { id });
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound($"Draft discard check out - revision with document number {id} could not be found.");
            }
            catch (ReleasabilityException exception)
            {
                Logger.Warn($"Draft discard check out - could not open revision with document number {id}. Releasability server error: {exception.Message}");

                result = GetDocumentAccessDeniedErrorView().ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Processes a request to return a modal confirming the deletion of a <see cref="IDocument"/> draft.
        /// </summary>
        /// <param name="id">The <see cref="IDocument"/> Id, containing the draft <see cref="Revision"/> to delete.</param>
        /// <returns>A modal view for confirming the deletion of a <see cref="IDocument"/> draft <see cref="Revision"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteDraftModal(int id)
        {
            var document = GetRepository<Document>().Get(id);
            var permissionService = _documentPermissionServiceFactory.GetServiceForDocument(document, GetCurrentUser());
            if (!permissionService.CanDeleteDraft(document))
            {
                throw new MissingPermissionException($"User does not have permission to delete draft of document ID: {document.Id}");
            }

            var viewModel = new DeleteDraftViewModel(document);
            return PartialView("DeleteDraftModal/DeleteDraftModal", viewModel);
        }

        /// <summary>
        /// Process a request to delete a draft <see cref="Revision"/> for a <see cref="IDocument"/>.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="IDocument"/> to delete a draft <see cref="Revision"/> for.</param>
        /// <returns>Success or error result of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult DeleteDraftForDocument(int documentId)
        {
            var document = UnitOfWork.GetRepository<Document>().Get(documentId);
            var returnResult = PartialView("DeleteDraftModal/DeleteDraftModalSuccess");

            var permissionService = _documentPermissionServiceFactory.GetServiceForDocument(document, GetCurrentUser());
            if (!permissionService.CanDeleteDraft(document))
            {
                throw new MissingPermissionException($"User does not have permission to delete draft of document ID: {document.Id}");
            }

            if (document.HasDraft == false)
            {
                throw new RevisionNotFoundException($"A draft revision cannot be found for document {document.DocumentName}");
            }

            _documentRevisionService.DraftDelete(document.Draft, GetCurrentUser());

            return returnResult;
        }

        /// <summary>
        /// Method for returning the ArchivedDocumentsUnderCommentOrSilence page.
        /// </summary>
        /// <returns>View page.</returns>
        [HttpGet]
        [RequireIsNatoSupportStaff]
        public ActionResult ArchivedDocumentsUnderCommentOrSilence()
        {
            var builder = new DocumentsUnderCommentOrSilenceViewModelBuilder(_documentPermissionServiceFactory, _imsDocumentService, _imsDocumentViewConfigurationService, GetCurrentUser());

            var viewModel = builder
                .Build(true);

            return View("ArchivedDocumentsUnderCommentOrSilence", viewModel);
        }

        /// <summary>
        /// Method for getting the ArchiveImsDocumentModal.
        /// </summary>
        /// <param name="id">The Id of the document to archive.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        [RequireIsNatoSupportStaff]
        public ActionResult ArchiveImsDocumentModal(int id)
        {
            var returnResult = default(ActionResult);
            var document = _imsDocumentService.Get(id);

            if (document.ActionType != ImsDocumentActionType.None &&
                _imsDocumentViewConfigurationService.IsShownInList(document))
            {
                returnResult = PartialView("_ArchiveImsDocumentModal", new ShowHideImsDocumentViewModel(id));
            }
            else
            {
                throw new InvalidOperationException("Document must be under a Comment Period / Silence procedure and unarchived in order to be archived.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for archiving an <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="viewModel">The viewModel with the Id of the <see cref="ImsDocument"/> to archive.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [RequireIsNatoSupportStaff]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult ArchiveImsDocument(ShowHideImsDocumentViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var document = _imsDocumentService.Get(viewModel.DocumentId.Value);

            if (document.ActionType != ImsDocumentActionType.None &&
                _imsDocumentViewConfigurationService.IsShownInList(document))
            {
                _imsDocumentViewConfigurationService.SetViewStatus(document, false);
                ProvideFeedback(MessageType.Success, "Successfully archived document");
            }
            else
            {
                throw new InvalidOperationException("Document must be under a Comment Period / Silence procedure and unarchived in order to be archived.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the UnarchiveImsDocumentModal.
        /// </summary>
        /// <param name="id">The Id of the document to archive.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        [RequireIsNatoSupportStaff]
        public ActionResult UnarchiveImsDocumentModal(int id)
        {
            var returnResult = default(ActionResult);
            var document = _imsDocumentService.Get(id);

            if (document.ActionType != ImsDocumentActionType.None &&
                _imsDocumentViewConfigurationService.IsShownInList(document) == false)
            {
                returnResult = PartialView("_UnarchiveImsDocumentModal", new ShowHideImsDocumentViewModel(id));
            }
            else
            {
                throw new InvalidOperationException("Document must be under a Comment Period / Silence procedure and archived in order to be unarchived.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for unarchiving an <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="viewModel">The viewModel to get the Id of the <see cref="ImsDocument"/> to unarchive.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [RequireIsNatoSupportStaff]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult UnarchiveImsDocument(ShowHideImsDocumentViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var document = _imsDocumentService.Get(viewModel.DocumentId.Value);

            if (document.ActionType != ImsDocumentActionType.None &&
                _imsDocumentViewConfigurationService.IsShownInList(document) == false)
            {
                _imsDocumentViewConfigurationService.SetViewStatus(document, true);
                ProvideFeedback(MessageType.Success, "Successfully unarchived document");
            }
            else
            {
                throw new InvalidOperationException("Document must be under a Comment Period / Silence procedure and archived in order to be unarchived.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting a view page with all the documents under a comment period or silence procedure.
        /// </summary>
        /// <returns>A view page of all the documents under a comment period or silence procedure.</returns>
        [HttpGet]
        [RequireNatoUser]
        public ActionResult DocumentsUnderCommentOrSilence()
        {
            var builder = new DocumentsUnderCommentOrSilenceViewModelBuilder(_documentPermissionServiceFactory, _imsDocumentService, _imsDocumentViewConfigurationService, GetCurrentUser());

            var viewModel = builder
                .Build();

            return View("DocumentsUnderCommentOrSilence", viewModel);
        }

        /// <summary>
        /// Returns a view for creating an extension for a document
        /// </summary>
        /// <param name="id">Id of the document to create an extension for</param>
        /// <returns>View for creating an extension for a document</returns>
        [HttpGet]
        public ActionResult Extension(int id)
        {
            var returnResult = default(ActionResult);
            try
            {
                var document = GetRepository<Ac322Document>().Get(id);
                var permissionService = _documentPermissionServiceFactory.GetServiceForDocument(document, GetCurrentUser());
                permissionService.RequiresDocumentPermission(document, Permission.NewDgwmDocumentRevision);

                if (document.GetUnpublishedRevision() != null)
                {
                    throw new UnPublishedRevisionException(
                        string.Format(
                            "Document revision is currently unpublished. Document Id - {0}",
                            document.DocumentNumber));
                }

                var viewModelFactory = new NewAc322ExtensionViewModelFactory(
                    UnitOfWork,
                    GetCurrentUser(),
                    document.Group,
                    document,
                    _imsHeaderLogoService,
                    _releasabilityEditorModelBuilder,
                    _classificationEditorModelBuilder);
                var viewModel = viewModelFactory.Build();
                return View("Extension", viewModel);
            }
            catch (EntityNotFoundException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = "AC322 Document Not Found";
                ViewData["ErrorMessage"] = "The requested document could not be found.";
                returnResult = View("ErrorAlert");
            }
            catch (UnPublishedRevisionException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = "Document Not Published";
                ViewData["ErrorMessage"] =
                    "The requested document to create an extension for has not been published. Please publish the document and try again.";
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for creating an IMS Supplementary document
        /// </summary>
        /// <param name="id">Id of the document to create the supplement for</param>
        /// <returns>View for creating an IMS Supplementary document</returns>
        [HttpGet]
        public ActionResult ImsSupplement(int id)
        {
            var returnResult = default(ActionResult);
            try
            {
                var document = GetRepository<Document>().Get(id);
                var permissionService = _documentPermissionServiceFactory.GetServiceForDocument(document, GetCurrentUser());
                permissionService.RequiresDocumentPermission(document, Permission.NewDgwmDocumentRevision);

                if (document.GetUnpublishedRevision() != null)
                {
                    throw new UnPublishedRevisionException(
                        string.Format(
                            "Document revision is currently unpublished. Document Id - {0}",
                            document.DocumentNumber));
                }

                var viewConfigurator = new DocumentGenerationPartialViewConfigurationFactory(
                UnitOfWork,
                GetCurrentUser(),
                _imsHeaderLogoService,
                document.Group,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder);
                var viewConfiguration = viewConfigurator.GetDocumentGenerationPartialViewConfiguration(GetRepository<DocumentType>().Get(document.Type.Id));
                RequireCurrentUserHasGroupPermission(document.Group, viewConfiguration.Permission);

                ImsSupplementViewModelFactory viewModelFactory = new ImsSupplementViewModelFactory(UnitOfWork);
                ImsSupplementViewModel viewModel = viewModelFactory.PopulateViewModel((ImsDocument)document, (NewExternalImsDocumentViewModel)viewConfiguration.Model);

                returnResult = View(viewModel);
            }
            catch (EntityNotFoundException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = "AC322 Document Not Found";
                ViewData["ErrorMessage"] = "The requested document could not be found.";
                returnResult = View("ErrorAlert");
            }
            catch (UnPublishedRevisionException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = "Existing Supplementary Document Not Published";
                ViewData["ErrorMessage"] = ex.Message;
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a form to create a new comment sheet.
        /// </summary>
        /// <param name="id">Database ID of the Change Proposal the comment sheet is for.</param>
        /// <returns>Form to create a comment sheet.</returns>
        [HttpGet]
        [GroupSideBar("id", ResolverIdSource.DocumentId)]
        public ActionResult NewComment(int id)
        {
            var result = default(ActionResult);

            try
            {
                var changeProposal = GetRepository<ChangeProposal>().Get(id);

                var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(changeProposal, GetCurrentUser());
                documentPermissionService.RequiresDocumentPermission(
                    changeProposal,
                    Permission.ChangeProposalCommentSheetGenerate);

                if (changeProposal.Group.HasCurrentMeeting == false)
                {
                    throw new NoCurrentMeetingException();
                }

                var viewModel = new NewCommentViewModel
                {
                    DocumentId = changeProposal.Id,
                    Classification = new ClassificationEditorModel(changeProposal.Classification.Id),
                    CreateTemplate = true
                };
                PopulateNewCommentViewModelFields(viewModel, changeProposal);

                result = View("NewComment", viewModel);
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound("The requested Change Proposal could not be found.");
            }
            catch (NoCurrentMeetingException)
            {
                var errorAlertView = new ErrorAlertView
                {
                    Title = "No current meeting",
                    Message = "Cannot create a new comment sheet when the group does not have an active meeting."
                };
                result = errorAlertView.ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Creates a new comment sheet revision.
        /// </summary>
        /// <param name="model">Details to use to create the comment sheet.</param>
        /// <returns>Redirect to created comment sheet, or error with form on failure.</returns>
        [HttpPost]
        [GroupSideBar("id", ResolverIdSource.DocumentId)]
        [ValidateAntiForgeryToken]
        public ActionResult NewComment(NewCommentViewModel model)
        {
            var result = default(ActionResult);
            var changeProposal = default(ChangeProposal);

            try
            {
                changeProposal = GetRepository<ChangeProposal>().Get(model.DocumentId);

                var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(changeProposal, GetCurrentUser());
                documentPermissionService.RequiresDocumentPermission(
                    changeProposal,
                    Permission.ChangeProposalCommentSheetGenerate);

                if (!ModelState.IsValid)
                {
                    throw new ModelStateException();
                }

                var classification = GetRepository<Classification>().Get(model.Classification.ClassificationId.Value);
                var releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers);

                var commentSheetId = _documentsService.RaiseCommentSheet(
                    changeProposal,
                    GetCurrentUser(),
                    classification,
                    releasability,
                    GetSharePointContext(),
                    model.CreateTemplate);

                result = RedirectToAction("Document", new { id = commentSheetId });
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound("The requested Change Proposal could not be found.");
            }
            catch (ModelStateException)
            {
                PopulateNewCommentViewModelFields(model, changeProposal);
                result = View("NewComment", model);
            }
            catch (CannotReviseDocumentException exception)
            {
                PopulateNewCommentViewModelFields(model, changeProposal);
                ModelState.AddModelError(string.Empty, exception.Message);
                result = View("NewComment", model);
            }
            catch (ModelInvalidException ex)
            {
                ModelState.AddModelErrors(ex.ModelErrors);
                Response.StatusCode = 400;
            }

            return result;
        }

        /// <summary>
        /// Gets a form to create a new comment sheet for a Multi Document group.
        /// </summary>
        /// <param name="id">Database ID of the Change Proposal Group the comment sheet is for.</param>
        /// <returns>Form to create a comment sheet.</returns>
        [HttpGet]
        [GroupSideBar("id", ResolverIdSource.DocumentId)]
        public ActionResult NewMultiLinkComment(int id)
        {
            var result = default(ActionResult);

            try
            {
                var changeProposalGroup = GetRepository<ChangeProposalGroupBase>().Get(id);

                var documentPermissionService = _documentPermissionServiceFactory
                    .GetServiceForDocument(changeProposalGroup.ChangeProposals.First(), GetCurrentUser());
                documentPermissionService.RequiresDocumentPermission(
                    changeProposalGroup.ChangeProposals.First(),
                    Permission.ChangeProposalCommentSheetGenerate);

                if (changeProposalGroup.Group.HasCurrentMeeting == false)
                {
                    throw new NoCurrentMeetingException();
                }

                var viewModel = new NewMultiLinkCommentViewModel
                {
                    MultiLinkGroupId = changeProposalGroup.Id,
                    MultiLinkGroupNumber = changeProposalGroup.DocumentNumberPrefix,
                    Classification = new ClassificationEditorModel(changeProposalGroup.ChangeProposals.First().Classification.Id),
                    CreateTemplate = true
                };
                PopulateNewMultiLinkCommentViewModelFields(viewModel, changeProposalGroup);

                result = View("NewMultiLinkComment", viewModel);
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound("The requested Multi Document Group could not be found.");
            }
            catch (NoCurrentMeetingException)
            {
                var errorAlertView = new ErrorAlertView
                {
                    Title = "No current meeting",
                    Message = "Cannot create a new comment sheet when the group does not have an active meeting."
                };
                result = errorAlertView.ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Creates a new Multi Document comment sheet revision.
        /// </summary>
        /// <param name="model">Details to use to create the comment sheet.</param>
        /// <returns>Redirect to created comment sheet, or error with form on failure.</returns>
        [HttpPost]
        [GroupSideBar("id", ResolverIdSource.DocumentId)]
        [ValidateAntiForgeryToken]
        public ActionResult NewMultiLinkComment(NewMultiLinkCommentViewModel model)
        {
            var result = default(ActionResult);
            var changeProposalGroup = default(ChangeProposalGroupBase);

            try
            {
                changeProposalGroup = GetRepository<ChangeProposalGroupBase>().Get(model.MultiLinkGroupId);

                var documentPermissionService = _documentPermissionServiceFactory
                    .GetServiceForDocument(changeProposalGroup.ChangeProposals.First(), GetCurrentUser());
                documentPermissionService.RequiresDocumentPermission(
                    changeProposalGroup.ChangeProposals.First(),
                    Permission.ChangeProposalCommentSheetGenerate);

                if (!ModelState.IsValid)
                {
                    throw new ModelStateException();
                }

                var classification = GetRepository<Classification>().Get(model.Classification.ClassificationId.Value);
                var releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers);

                var commentSheetId = _documentsService.RaiseMultiLinkCommentSheet(
                    changeProposalGroup,
                    GetCurrentUser(),
                    classification,
                    releasability,
                    GetSharePointContext(),
                    model.CreateTemplate);

                result = RedirectToAction("Document", new { id = commentSheetId });
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound("The requested Change Proposal could not be found.");
            }
            catch (ModelStateException)
            {
                PopulateNewMultiLinkCommentViewModelFields(model, changeProposalGroup);
                result = View("NewMultiLinkComment", model);
            }
            catch (CannotReviseDocumentException exception)
            {
                PopulateNewMultiLinkCommentViewModelFields(model, changeProposalGroup);
                ModelState.AddModelError(string.Empty, exception.Message);
                result = View("NewMultiLinkComment", model);
            }
            catch (ModelInvalidException ex)
            {
                ModelState.AddModelErrors(ex.ModelErrors);
                Response.StatusCode = 400;
            }

            return result;
        }

        /// <summary>
        /// Gets a form to create a new revision for a document.
        /// </summary>
        /// <param name="id">The ID of the document to create the new revision for.</param>
        /// <returns>View containing form to create a new revision.</returns>
        [HttpGet]
        [GroupSideBar("id", ResolverIdSource.DocumentId)]
        public ActionResult NewRevision(int id)
        {
            var result = default(ActionResult);

            try
            {
                var documentBeingRevised = GetRepository<Document>().Get(id);

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(documentBeingRevised, GetCurrentUser());
                documentPermissionService.RequiresDocumentPermissionFromProperty(
                    documentBeingRevised,
                    document => document.NewRevisionPermission);

                documentBeingRevised.CheckIsRevisable();

                var viewModel = new NewRevisionViewModel
                {
                    DocumentId = documentBeingRevised.Id,
                    Classification = new ClassificationEditorModel(documentBeingRevised.Classification.Id),
                    Releasability = new ReleasabilityEditorModel(documentBeingRevised.Releasability.Id),
                    Title = documentBeingRevised.Title
                };
                PopulateNewRevisionViewModelCommonFields(viewModel, documentBeingRevised);

                result = View("NewRevision", viewModel);
            }
            catch (CannotReviseDocumentException exception)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Document Not Revisable",
                    Message = exception.Message
                };
                result = errorView.ErrorViewResult;
            }
            catch (NoCurrentMeetingException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "No Current Meeting",
                    Message = "The group this document belongs to does not have a current meeting."
                };
                result = errorView.ErrorViewResult;
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound(string.Format("Document ID {0} was not found.", id));
            }

            return result;
        }

        /// <summary>
        /// Handles creation of a new revision for a document.
        /// </summary>
        /// <param name="model">Data to use when creating the new revision.</param>
        /// <returns>View with error on failure, redirect to document page on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("WorkFlowId", ResolverIdSource.DocumentId)]
        public ActionResult NewRevision([Bind(Exclude = "Id")] NewRevisionViewModel model)
        {
            var result = default(ActionResult);

            var documentBeingRevised = default(Document);
            try
            {
                documentBeingRevised = GetRepository<Document>().Get(model.DocumentId);

                documentBeingRevised.Title = model.Title;

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(documentBeingRevised, GetCurrentUser());
                documentPermissionService.RequiresDocumentPermissionFromProperty(
                    documentBeingRevised,
                    document => document.NewRevisionPermission);

                if (!ModelState.IsValid)
                {
                    throw new ModelStateException();
                }

                var classification = GetRepository<Classification>().Get(model.Classification.ClassificationId.Value);
                var releasability = _releasabilityMembersHelper.DetermineReleasabilityFromViewModel(
                    model.Releasability.ReleasabilityId, model.Releasability.OriginatorsChoiceMembers);

                var documentRevisioner = new DocumentRevisioner(UnitOfWork, _documentRevisionService, _releasabilityService);
                documentRevisioner.NewRevision(documentBeingRevised, classification, releasability, GetCurrentUser(), model.Title);

                result = RedirectToAction("Document", new { id = model.DocumentId });
            }
            catch (CannotReviseDocumentException exception)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Unable to Revise Document",
                    Message = exception.Message
                };
                result = errorView.ErrorViewResult;
            }
            catch (ModelStateException)
            {
                PopulateNewRevisionViewModelCommonFields(model, documentBeingRevised);
                result = View("NewRevision", model);
            }
            catch (ModelInvalidException ex)
            {
                ModelState.AddModelErrors(ex.ModelErrors);
                Response.StatusCode = 400;
            }

            return result;
        }

        /// <summary>
        /// Processes a request to return a modal confirming the publication of a <see cref="IDocument"/> draft.
        /// </summary>
        /// <param name="id">The <see cref="IDocument"/> Id, containing the draft <see cref="Revision"/> to publish.</param>
        /// <returns>A modal view for confirming the publication of a <see cref="IDocument"/> draft <see cref="Revision"/>.</returns>
        [HttpGet]
        public PartialViewResult PublishDraftModal(int id)
        {
            var documentPublishing = GetRepository<Document>().Get(id);

            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(documentPublishing, GetCurrentUser());
            documentPermissionService.RequiresDocumentPermissionFromProperty(
                documentPublishing,
                document => document.PublishRejectPermission);

            var viewModel = new PublishDraftViewModel(documentPublishing);
            return PartialView("PublishDraftModal/PublishDraftModal", viewModel);
        }

        /// <summary>
        /// Processes a request to return a modal confirming the publication of a <see cref="IDocument"/> draft that is under silence / comment period.
        /// </summary>
        /// <param name="id">The <see cref="IDocument"/> Id, containing the draft <see cref="Revision"/> to publish.</param>
        /// <returns>A modal view for confirming the publication of a <see cref="IDocument"/> draft <see cref="Revision"/>.</returns>
        /// <remarks>Same as <see cref="PublishDraftModal(int)"/>, but returns a different view with a different warning.</remarks>
        [HttpGet]
        public PartialViewResult PublishAnywayDraftModal(int id)
        {
            var documentPublishing = GetRepository<Document>().Get(id);

            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(documentPublishing, GetCurrentUser());
            documentPermissionService.RequiresDocumentPermissionFromProperty(
                documentPublishing,
                document => document.PublishRejectPermission);

            var viewModel = new PublishDraftViewModel(documentPublishing);
            return PartialView("PublishDraftModal/PublishAnywayDraftModal", viewModel);
        }

        /// <summary>
        /// Process a request to publish a draft <see cref="Revision"/> for a <see cref="IDocument"/>.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="IDocument"/> to publish a draft <see cref="Revision"/> for.</param>
        /// <returns>Success or error result of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult PublishDraftForDocument(int documentId)
        {
            var documentPublishing = GetRepository<Document>().Get(documentId);

            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(documentPublishing, GetCurrentUser());
            documentPermissionService.RequiresDocumentPermissionFromProperty(
                documentPublishing,
                document => document.PublishRejectPermission);

            var documentWorkflow = DocumentWorkflowFactory.GetDocumentWorkflow(
                UnitOfWork,
                documentPublishing,
                _documentRevisionService);
            documentWorkflow.Publish(GetCurrentUser());

            var notificationService = new NotificationService(UnitOfWork, _mailHandler, _urlService);
            notificationService.NotifyDraftPublish(documentPublishing);

            return PartialView("PublishDraftModal/PublishDraftModalSuccess");
        }

        /// <summary>
        /// Reject a draft that has been requested to be published.
        /// </summary>
        /// <param name="model">Model containing data about the draft to reject.</param>
        /// <returns>Redirect to document details with outcome in TempData.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult RejectDraft(DraftRejectionViewModel model)
        {
            var result = default(PartialViewResult);

            using (var transaction = GetRepository<Revision>().BeginTransaction())
            {
                try
                {
                    if (!ModelState.IsValid)
                    {
                        throw new ModelStateException();
                    }

                    var draftToReject = GetRepository<Document>().Get(model.Id).GetUnpublishedRevision();

                    var documentPermissionService =
                        _documentPermissionServiceFactory.GetServiceForDocument(draftToReject.Document, GetCurrentUser());
                    documentPermissionService.RequiresDocumentPermissionFromProperty(
                        draftToReject.Document,
                        document => document.PublishRejectPermission);

                    draftToReject.SetToDraft();
                    GetRepository<Revision>().Save(draftToReject);

                    var notificationService = new NotificationService(UnitOfWork, _mailHandler, _urlService);
                    notificationService.NotifyDraftRejection(draftToReject.Document, GetCurrentUser(), model.Reason);

                    transaction.Commit();

                    result = PartialView("RejectDraftModal/_RejectDraftModalSuccessPartial", model);
                }
                catch (ModelStateException)
                {
                    result = PartialView("RejectDraftModal/_RejectDraftModalFormPartial", model);
                }
                catch (Exception exception)
                {
                    transaction.Rollback();

                    var errorId = Logger.LogUnhandledException(exception);
                    ModelState.AddModelError(
                        string.Empty,
                        "An unknown error occurred. If problems persist contact system support. Error reference: " +
                        errorId);

                    result = PartialView("RejectDraftModal/_RejectDraftModalFormPartial", model);
                }
            }

            return result;
        }

        /// <summary>
        /// Send a request for a draft document to be published.
        /// </summary>
        /// <param name="id">ID of the document containing the draft to be published.</param>
        /// <returns>Redirect to document page on success.</returns>
        [RequireInGroup("id", ResolverIdSource.DocumentId)]
        public ActionResult RequestPublish(int id)
        {
            var draftRevision = GetRepository<Document>().Get(id).GetUnpublishedRevision();

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(draftRevision.Document, GetCurrentUser());
            documentPermissionService.RequiresDocumentPermissionFromProperty(
                draftRevision.Document,
                document => document.RequestPublishPermission);

            draftRevision.SetToApprovalPending();
            GetRepository<Revision>().Save(draftRevision);

            var notificationService = new NotificationService(UnitOfWork, _mailHandler, _urlService);
            notificationService.NotifyDraftPublishRequest(draftRevision.Document, GetCurrentUser());

            TempData["RequestPublishSuccess"] = true;
            return RedirectToAction("Document", new { id });
        }

        /// <summary>
        /// Gets a view containing a table of draft documents.
        /// </summary>
        /// <param name="id">Database ID of the group to get the drafts for.</param>
        /// <returns>View containing a table of draft documents the current user can view.</returns>
        [HttpGet]
        [RequireInGroup("id")]
        [GroupSideBar("id")]
        public ActionResult Unpublished(int id)
        {
            var result = default(ActionResult);

            try
            {
                var group = GetRepository<Group>().Get(id);

                var documentLoader = new DocumentLoader(UnitOfWork, Logger);

                var unpublishedRevisions = documentLoader.GetUnpublishedRevisionsForUser(group, GetCurrentUser());
                unpublishedRevisions = unpublishedRevisions.OrderBy(revision => revision.Document.Title);

                result = View("Unpublished", GetDocumentDraftListViewModel(group, unpublishedRevisions));
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound("Requested item could not be found.");
            }

            return result;
        }

        /// <summary>
        /// Downloads a draft revision of a document.
        /// </summary>
        /// <param name="id">ID of the document to get the draft revision of.</param>
        /// <returns>Stream containing the draft document, or error view on failure.</returns>
        [HttpGet]
        public ActionResult ViewDraft(int id)
        {
            var result = default(ActionResult);

            try
            {
                var requestedDocument = GetRepository<Document>().Get(id);
                var revision = requestedDocument.GetUnpublishedRevision();

                if (revision == null)
                {
                    throw new Exception("No draft revision.");
                }

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(requestedDocument, GetCurrentUser());
                if (!documentPermissionService.CanViewDraft(requestedDocument))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to view draft of document ID: " + id);
                }

                var documentStream = _documentRevisionService.DraftFileStream(revision, GetCurrentUser());

                result = new FileStreamResult(documentStream, revision.DraftFile.Type.ContentType)
                {
                    FileDownloadName = SharePointFilenameValidator.GetValidSharePointFilename(revision.DraftFile.FullFileName)
                };
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound($"View draft - revision with document number {id} could not be found.");
            }
            catch (ReleasabilityException exception)
            {
                Logger.Warn($"View draft - could not open revision with document number {id}. Releasability server error: {exception.Message}");

                result = GetDocumentAccessDeniedErrorView().ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Downloads the requested document revision.
        /// </summary>
        /// <param name="id">Database ID of the revision to download.</param>
        /// <param name="original">Whether to get the original or converted file.</param>
        /// <returns>File stream of the requested revision document.</returns>
        [HttpGet]
        public ActionResult ViewRevision(int id, bool original)
        {
            var result = default(ActionResult);

            try
            {
                var revision = GetRepository<Revision>().Get(id);

                var revisionFile = revision.PublishedFile;
                if (original)
                {
                    revisionFile = revision.PublishedOriginalFile;
                }

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(revision.Document, GetCurrentUser());
                documentPermissionService.RequiresDocumentPermissionFromProperty(
                    revision.Document,
                    document => document.ViewPublishedRevisionPermission);

                var documentStream = _documentRevisionService.PublishedFileStream(revision, revisionFile, GetCurrentUser());

                result = new FileStreamResult(documentStream, revisionFile.Type.ContentType)
                {
                    FileDownloadName = SharePointFilenameValidator.GetValidSharePointFilename(revisionFile.FullFileName)
                };
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound($"View published - revision {id} could not be found.");
            }
            catch (ReleasabilityException exception)
            {
                Logger.Warn($"View published - could not open revision {id}. Releasability server error: {exception.Message}");

                result = GetDocumentAccessDeniedErrorView().ErrorViewResult;
            }
            catch (RevisionFileNotFoundException exception)
            {
                Logger.Warn($"View published - could not open revision {id}. SharePoint server error: {exception.Message}");

                var errorView = new ErrorAlertView
                {
                    Title = "Electronic Copy Not Found",
                    Message = "The electronic copy of the requested document could not be found."
                };
                result = errorView.ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Gets an enumerable of view models for a specific entry in the draft documents list.
        /// </summary>
        /// <param name="draftRevisions">Draft revisions to convert to view models.</param>
        /// <returns>IEnumerable of view models for each draft revision.</returns>
        private IEnumerable<UnpublishedDocumentListItemViewModel> ConvertRevisionsToDocumentDraftViewModels(
            IEnumerable<Revision> draftRevisions)
        {
            var viewModels = draftRevisions.Select(
                revision => new UnpublishedDocumentListItemViewModel
                {
                    DocumentId = revision.Document.Id,
                    Title = revision.Document.Title,
                    DocumentNumber = revision.DocumentNumber,
                    Classification = revision.Classification.Name,
                    Owner = revision.Document.Originator.Abbreviation,
                    Type = revision.Document.Type.Name,
                    Status = revision.Status
                });

            return viewModels;
        }

        /// <summary>
        /// Gets the view model for the Drafts table view.
        /// </summary>
        /// <param name="group">The group the drafts table is for.</param>
        /// <param name="draftRevisions">Draft revisions to use in the table.</param>
        /// <returns>View model containing passed draft revisions.</returns>
        private UnpublishedDocumentListViewModel GetDocumentDraftListViewModel(
            Group group,
            IEnumerable<Revision> draftRevisions)
        {
            var viewModel = new UnpublishedDocumentListViewModel
            {
                Group = group.Name,
                UnpublishedDocuments = ConvertRevisionsToDocumentDraftViewModels(draftRevisions)
            };

            return viewModel;
        }

        /// <summary>
        /// If the document is under collaboration, notify the documents originator that the
        /// document status has been updated
        /// </summary>
        /// <param name="document">Document that has been updated</param>
        /// <param name="reason">The notification reason.</param>
        private void NotifyOriginator(Document document, CollaborationChangeReason reason)
        {
            var documentCollaboration = document.GetUnpublishedRevision().ActiveCollaboration;

            if (documentCollaboration != null &&
                documentCollaboration.OriginatorUser.Id != GetCurrentUser().Id)
            {
                _collaborationMailBuilder
                    .SetDocumentCollaboration(documentCollaboration)
                    .SetReason(reason)
                    .NotifyOriginator();
            }
        }

        /// <summary>
        /// Populates NewCommentBaseViewModel properties which are not sent back by the browser.
        /// </summary>
        /// <param name="model">The view model to populate.</param>
        /// <param name="document">Document to get releasability from.</param>
        private void PopulateNewCommentBaseViewModelFields(NewCommentBaseViewModel model, Document document)
        {
            model.Classification = _classificationEditorModelBuilder
                .Build();
            model.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(GetCurrentUser())
                .SetSelectedReleasability(document.Releasability)
                .Build();
        }

        /// <summary>
        /// Populates NewCommentViewModel properties which are not sent back by the browser.
        /// </summary>
        /// <param name="model">The view model to populate.</param>
        /// <param name="document">The document to use to populate document properties.</param>
        private void PopulateNewCommentViewModelFields(NewCommentViewModel model, Document document)
        {
            model.DocumentId = document.Id;
            model.DocumentNumber = document.DocumentName;
            PopulateNewCommentBaseViewModelFields(model, document);
        }

        /// <summary>
        /// Populates NewMultiLinkCommentViewModel properties which are not sent back by the browser.
        /// </summary>
        /// <param name="model">The view model to populate.</param>
        /// <param name="group">The group to use to populate Multi Document properties.</param>
        private void PopulateNewMultiLinkCommentViewModelFields(
            NewMultiLinkCommentViewModel model,
            ChangeProposalGroupBase group)
        {
            model.MultiLinkGroupId = group.Id;
            model.MultiLinkGroupNumber = group.DocumentNumberPrefix;

            // TODO: This assumes that all the change proposals in a group will have the same
            PopulateNewCommentBaseViewModelFields(model, group.ChangeProposals.First());
        }

        /// <summary>
        /// Populates NewRevisionViewModel properties which are not sent back by the browser.
        /// </summary>
        /// <param name="model">The view model to populate.</param>
        /// <param name="document">The document to use to populate document properties.</param>
        private void PopulateNewRevisionViewModelCommonFields(NewRevisionViewModel model, Document document)
        {
            model.DocumentId = document.Id;
            model.DocumentNumber = document.DocumentName;
            model.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(document.Classification.Id)
                .Build();
            model.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(GetCurrentUser())
                .SetSelectedReleasability(document.Releasability)
                .Build();
        }

        /// <summary>
        /// Gets an <see cref="ErrorAlertView"/> containing an error message for when a
        /// <see cref="Domain.Models.User"/> is denied access to a document.
        /// </summary>
        /// <returns><see cref="ErrorAlertView"/> containing document access denied error message.</returns>
        private ErrorAlertView GetDocumentAccessDeniedErrorView()
        {
            return new ErrorAlertView
            {
                Title = "Access Denied",
                Message = "You cannot access this document.",
                Description = "Access has been restricted based on your account information."
            };
        }

        /// <summary>
        /// Determines whether the input <see cref="User"/> can view the collaboration history of a collaboration.
        /// </summary>
        /// <param name="collaboration">The collaboration in question.</param>
        /// <param name="currentUser">The <see cref="User"/> to check.</param>
        /// <returns>Either true or false.</returns>
        private bool CanViewHistory(DocumentCollaboration collaboration, Domain.Models.User currentUser)
        {
            var returnValue = false;

            foreach (var collaborator in collaboration.Collaborators)
            {
                if (collaborator.User == currentUser)
                {
                    returnValue = true;
                }
            }

            if (collaboration.OriginatorUser == currentUser)
            {
                returnValue = true;
            }

            return returnValue;
        }
    }
}
