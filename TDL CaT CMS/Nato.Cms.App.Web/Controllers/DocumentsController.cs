using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.Documents;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Group = Nato.Cms.Domain.Models.Group;
using Document = Nato.Cms.Domain.Models.Document;
using DocumentFormat.OpenXml.Packaging;
using System.IO;
using DocumentFormat.OpenXml.Wordprocessing;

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
        private readonly CollaborationMailSender _collaborationMailBuilder;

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
        /// Service for accessing IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoFileService _imsHeaderLogoService;

        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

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
        public DocumentsController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMailHandler mailHandler,
            IUrlService urlService,
            INotificationService notificationService,
            IImsHeaderLogoFileService imsHeaderLogoService,
            IGroupLogoService groupLogoService,
            IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _mailHandler = mailHandler;
            _urlService = urlService;
            _documentsService = new DocumentsService(
                UnitOfWork,
                Logger,
                imsHeaderLogoService,
                groupLogoService,
                documentRevisionService);
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(
                unitOfWork,
                PermissionChecker,
                documentRevisionService);
            _collaborationMailBuilder = new CollaborationMailSender(notificationService);
            _imsHeaderLogoService = imsHeaderLogoService;
            _documentRevisionService = documentRevisionService;
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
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

                var fileType = UnitOfWork.GetRepository<FileType>().GetFileTypeFromFileName(model.UploadedFile.FileName);
                _documentRevisionService.DraftCheckIn(documentCheckingIn.Draft, model.UploadedFile.InputStream, fileType, GetCurrentUser(), "Checked in via the NATO CMS.");
                UnitOfWork.GetRepository<Revision>().Save(documentCheckingIn.Draft);

                var notificationService = new NotificationService(UnitOfWork, _mailHandler, _urlService);
                notificationService.NotifyDraftCheckedIn(documentCheckingIn, GetCurrentUser());
                NotifyOriginator(documentCheckingIn);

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
                AddErrorToModelState<CheckInViewModel>(
                    viewModel => viewModel.UploadedFile,
                    exception.Message);
                result = View("CheckIn", model);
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
        /// Display document details.
        /// </summary>
        /// <param name="id">Database ID of the document to show details of.</param>
        /// <returns>View containing document details.</returns>
        [GroupSideBar("id", ResolverIdSource.DocumentId)]
        public ActionResult Document(int id)
        {
            var result = default(ActionResult);
            var requestedDocument = GetRepository<Document>().Get(id);

            var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(requestedDocument, GetCurrentUser());
            documentPermissionService.RequireViewDocumentPermission(requestedDocument);

            var builderFactory = new DocumentViewModelBuilderFactory();
            var builder = builderFactory.GetBuilder(requestedDocument, _documentRevisionService);
            var viewModel = builder.Build(
                _documentRevisionService,
                requestedDocument,
                GetCurrentUser(),
                UnitOfWork,
                Logger);
            if (requestedDocument is ImsDocument
                && requestedDocument.GetUnpublishedRevision() != null
                && requestedDocument.GetUnpublishedRevision().DraftFile != null)
            {
                var model = (ImsDocumentViewModelBase)viewModel;

                var checkedOutCmsUser = _documentRevisionService.DraftCheckedOutTo(requestedDocument.GetLatestCreatedRevision());
                model.IsCheckedOutToUser = checkedOutCmsUser != null && checkedOutCmsUser.Id == GetCurrentUser().Id;

                result = View(builder.ViewName, model);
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

                var notificationService = new NotificationService(UnitOfWork, _mailHandler, _urlService);
                notificationService.NotifyDraftCheckedOut(documentCheckingOut, currentUser);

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

                var notificationService = new NotificationService(UnitOfWork, _mailHandler, _urlService);
                notificationService.NotifyDraftCheckOutDiscarded(documentDiscarding, currentUser);

                NotifyOriginator(documentDiscarding);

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
                    _imsHeaderLogoService);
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
                    ClassificationId = changeProposal.Classification.Id,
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

                var classification = GetRepository<Classification>().Get(model.ClassificationId);
                var releasability = GetDocumentReleasabilityFromPostBackData(model.Releasability);

                var commentSheetId = _documentsService.RaiseCommentSheet(
                    changeProposal,
                    GetCurrentUser(),
                    classification,
                    releasability,
                    GetSharePointContext());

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

            return result;
        }

        /// <summary>
        /// Gets a form to create a new comment sheet for a multi-link group.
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
                    ClassificationId = changeProposalGroup.ChangeProposals.First().Classification.Id,
                };
                PopulateNewMultiLinkCommentViewModelFields(viewModel, changeProposalGroup);

                result = View("NewMultiLinkComment", viewModel);
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound("The requested Multi Link Group could not be found.");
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
        /// Creates a new multi link comment sheet revision.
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

                var classification = GetRepository<Classification>().Get(model.ClassificationId);
                var releasability = GetDocumentReleasabilityFromPostBackData(model.Releasability);

                var commentSheetId = _documentsService.RaiseMultiLinkCommentSheet(
                    changeProposalGroup,
                    GetCurrentUser(),
                    classification,
                    releasability,
                    GetSharePointContext());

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
                    ClassificationId = documentBeingRevised.Classification.Id,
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

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(documentBeingRevised, GetCurrentUser());
                documentPermissionService.RequiresDocumentPermissionFromProperty(
                    documentBeingRevised,
                    document => document.NewRevisionPermission);

                if (!ModelState.IsValid)
                {
                    throw new ModelStateException();
                }

                var classification = GetRepository<Classification>().Get(model.ClassificationId);
                var releasability = GetDocumentReleasabilityFromPostBackData(model.Releasability);

                var documentRevisioner = new DocumentRevisioner(UnitOfWork, _documentRevisionService);
                documentRevisioner.NewRevision(documentBeingRevised, classification, releasability, GetCurrentUser());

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

            return result;
        }

        /// <summary>
        /// Publish a draft document to its group.
        /// </summary>
        /// <param name="id">Database ID of the document containing a draft.</param>
        /// <returns>Redirect to document view on success, error view otherwise.</returns>
        public ActionResult PublishDraft(int id)
        {
            var documentPublishing = GetRepository<Document>().Get(id);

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

            TempData["PublishSuccess"] = true;
            return RedirectToAction("Document", new { id });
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
        /// Builds the model used by the releasability view model editor for.
        /// </summary>
        /// <param name="document">Document to build the releasability model for.</param>
        /// <returns>Built releasability model.</returns>
        private EditorForReleasabilityViewModel BuildReleasabiltyModelForDocument(Document document)
        {
            var releasabilityViewModel = new EditorForReleasabilityViewModel();

            releasabilityViewModel.ReleasabilityId = document.Releasability.Id;

            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members =
                    _releasabilityMembersHelper.PopulateCommunityNations(
                        new ReleasabilityMembersViewModel(),
                        GetRepository<Community>().GetNatoCommunity(),
                        GetCurrentUser().Nationality)
            };

            releasabilityViewModel.OriginatorsChoiceReleasability =
                GetRepository<Releasability>().GetOriginatorsChoice();
            releasabilityViewModel.Releasabilities = GetReleasabilitiesSelectListForDocument(document);
            releasabilityViewModel.OriginatorsChoice = originatorsChoiceViewModelModal;

            return releasabilityViewModel;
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
                    DocumentNumber = revision.DocumentNumberForRevision,
                    Classification = revision.Classification.Name,
                    Owner = revision.Document.Originator.Abbreviation,
                    Type = revision.Document.Type.Name,
                    Status = revision.Status
                });

            return viewModels;
        }

        /// <summary>
        /// Gets a SelectList of classifications ordered by name.
        /// </summary>
        /// <returns>SelectList of classifications ordered by name.</returns>
        private SelectList GetClassificationsSelectList()
        {
            var classificationsList = new SelectList(
                GetRepository<Classification>().Get()
                    .OrderBy(classification => classification.Name),
                "Id",
                "Name");
            return classificationsList;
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
        /// Gets the document releasability from the post back data.
        /// </summary>
        /// <param name="releasabilityInformation">Model to get releasability from.</param>
        /// <returns>The chosen releasbility.</returns>
        private Releasability GetDocumentReleasabilityFromPostBackData(
            EditorForReleasabilityViewModel releasabilityInformation)
        {
            var releasabilityRepository = GetRepository<Releasability>();
            var selectedReleasability = releasabilityRepository.Get((int)releasabilityInformation.ReleasabilityId);

            bool userPickedOriginatorsChoice =
                selectedReleasability.Equals(releasabilityRepository.GetOriginatorsChoice());

            if (userPickedOriginatorsChoice)
            {
                selectedReleasability = SaveNewReleasabilityFromOriginatorChoiceData(releasabilityInformation);
                releasabilityInformation.ReleasabilityId = selectedReleasability.Id;
            }

            return selectedReleasability;
        }

        /// <summary>
        /// Gets the select list of releasabilties relevant to document
        /// </summary>
        /// <param name="document">Document to produce select list for</param>
        /// <returns>Generated select list</returns>
        private SelectList GetReleasabilitiesSelectListForDocument(Document document)
        {
            var releasabilityHelper = new ReleasabilityHelper(GetCurrentUser(), GetRepository<Releasability>());
            return releasabilityHelper.GetReleasabilitiesSelectListForDocument(document);
        }

        /// <summary>
        /// If the document is under collaboration, notify the documents originator that the
        /// document status has been updated
        /// </summary>
        /// <param name="document">Document that has been updated</param>
        private void NotifyOriginator(Document document)
        {
            var documentCollaboration = document.GetUnpublishedRevision().ActiveCollaboration;

            if (documentCollaboration == null)
            {
                return;
            }

            if (documentCollaboration.OriginatorUser.Id != GetCurrentUser().Id)
            {
                _collaborationMailBuilder
                    .SetDocumentCollaboration(documentCollaboration)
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
            model.Classifications = GetClassificationsSelectList();
            model.Releasability = BuildReleasabiltyModelForDocument(document);
        }

        /// <summary>
        /// Populates NewCommentViewModel properties which are not sent back by the browser.
        /// </summary>
        /// <param name="model">The view model to populate.</param>
        /// <param name="document">The document to use to populate document properties.</param>
        private void PopulateNewCommentViewModelFields(NewCommentViewModel model, Document document)
        {
            model.DocumentId = document.Id;
            model.DocumentNumber = document.DocumentNumber;
            PopulateNewCommentBaseViewModelFields(model, document);
        }

        /// <summary>
        /// Populates NewMultiLinkCommentViewModel properties which are not sent back by the browser.
        /// </summary>
        /// <param name="model">The view model to populate.</param>
        /// <param name="group">The group to use to populate multi link properties.</param>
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
            model.DocumentNumber = document.DocumentNumber;
            model.Classifications = GetClassificationsSelectList();
            model.Releasability = BuildReleasabiltyModelForDocument(document);
        }

        /// <summary>
        /// Generates a new releasability
        /// </summary>
        /// <param name="releasabilityInformation">Model to get releasability from.</param>
        /// <returns>The releasability saved in the database</returns>
        private Releasability SaveNewReleasabilityFromOriginatorChoiceData(
            EditorForReleasabilityViewModel releasabilityInformation)
        {
            var generatedOriginatorsChoiceReleasability = _releasabilityMembersHelper
                .ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(
                    releasabilityInformation.OriginatorsChoice.Members);
            GetRepository<Releasability>().Save(generatedOriginatorsChoiceReleasability);

            return generatedOriginatorsChoiceReleasability;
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

        [HttpGet]
        public ActionResult TestMerge()
        {
            var ac322Document = GetRepository<Ac322Document>().Get(8289);

            var ac322MergeService = new Ac322MergeService(_documentRevisionService, GetCurrentUser());
            var ac322Stream = ac322MergeService.CreateMergedDocument(ac322Document);

            ////// Load IP to be an annex from SP
            ////var ipDocument = GetRepository<CapabilityTeamDocument>().Get(8292);
            ////var ipDraftRevision = ipDocument.Draft;
            ////var ipDraftFileStream = _documentRevisionService.DraftFileStream(ipDraftRevision, GetCurrentUser());
            ////var ipLocalDraftFileStream = new MemoryStream();
            ////ipDraftFileStream.CopyTo(ipLocalDraftFileStream);

            ////// Make styles unique
            ////var ipWordprocessingDocument = WordprocessingDocument.Open(ipLocalDraftFileStream, true);
            ////var allStyles = ipWordprocessingDocument.MainDocumentPart.StyleDefinitionsPart.Styles.Elements<Style>();
            ////foreach(var style in allStyles)
            ////{
            ////    var styleNewId = $"annex1-{style.StyleId}";

            ////    // Update inheriting styles to use new ID
            ////    var inheritingStyles = allStyles.Where(a => a.BasedOn != null && a.BasedOn.Val == style.StyleId.InnerText);
            ////    foreach(var inheritingStyle in inheritingStyles)
            ////    {
            ////        inheritingStyle.BasedOn.Val = styleNewId;
            ////    }

            ////    // Update paragraphs using style to use new ID
            ////    var elementsUsingStyle = ipWordprocessingDocument.MainDocumentPart.Document.Descendants<ParagraphStyleId>().ToList();
            ////    elementsUsingStyle = elementsUsingStyle.Where(element => element.Val == style.StyleId.InnerText).ToList();
            ////    foreach(var elementUsingStyle in elementsUsingStyle)
            ////    {
            ////        elementUsingStyle.Val = styleNewId;
            ////    }

            ////    // Update runs using style to use new ID
            ////    var runElementsUsingStyle = ipWordprocessingDocument.MainDocumentPart.Document.Elements<RunStyle>().Where(element => element.Val == style.StyleId);
            ////    foreach (var runElementUsingStyle in runElementsUsingStyle)
            ////    {
            ////        // TODO: Test this
            ////        runElementUsingStyle.Val = styleNewId;
            ////    }

            ////    // Update style itself.
            ////    style.StyleId = styleNewId;
            ////    style.StyleName = new StyleName { Val = $"Annex 1 - {style.StyleName.Val}" };
            ////}

            ////// Remove headers and footers.
            ////ipWordprocessingDocument.MainDocumentPart.DeleteParts(ipWordprocessingDocument.MainDocumentPart.HeaderParts);
            ////ipWordprocessingDocument.MainDocumentPart.DeleteParts(ipWordprocessingDocument.MainDocumentPart.FooterParts);
            ////foreach(var headerReference in ipWordprocessingDocument.MainDocumentPart.Document.Descendants<HeaderReference>().ToList())
            ////{
            ////    headerReference.Remove();
            ////}
            ////foreach (var footerReference in ipWordprocessingDocument.MainDocumentPart.Document.Descendants<FooterReference>().ToList())
            ////{
            ////    footerReference.Remove();
            ////}

            ////// TODO: Replace section breaks?

            ////// Save changes to IP.
            ////ipWordprocessingDocument.MainDocumentPart.StyleDefinitionsPart.Styles.Save();
            ////ipWordprocessingDocument.MainDocumentPart.Document.Save();
            ////ipWordprocessingDocument.Close();
            ////ipLocalDraftFileStream.Position = 0;

            ////// Get AC/322 to put annexes in from SP
            ////var ac322Document = GetRepository<Ac322Document>().Get(8290);
            ////var ac322DraftRevision = ac322Document.Draft;
            ////var ac322DraftFileStream = _documentRevisionService.DraftFileStream(ac322DraftRevision, GetCurrentUser());
            ////var ac322LocalDraftFileStream = new MemoryStream();
            ////ac322DraftFileStream.CopyTo(ac322LocalDraftFileStream);
            ////var ac322WordprocessingDocument = WordprocessingDocument.Open(ac322LocalDraftFileStream, true);

            ////// Add a section break: new page to end of current AC/322 document
            ////var sectionPageBreakParagraph = new Paragraph();
            ////var sectionPageBreakParagraphProperties = new ParagraphProperties();
            ////var sectionPageBreakSectionProperties = new SectionProperties();
            ////var sectionPageBreakSectionType = new SectionType { Val = SectionMarkValues.NextPage };
            ////sectionPageBreakSectionProperties.Append(new HeaderReference { Type = HeaderFooterValues.Default, Id = "rId34" });
            ////sectionPageBreakSectionProperties.Append(sectionPageBreakSectionType);
            ////sectionPageBreakParagraphProperties.Append(sectionPageBreakSectionProperties);
            ////sectionPageBreakParagraph.Append(sectionPageBreakParagraphProperties);
            ////ac322WordprocessingDocument.MainDocumentPart.Document.Body.Elements<Paragraph>().Last().InsertAfterSelf(sectionPageBreakParagraph);

            ////var ipHeader = new Header(new Paragraph(new ParagraphProperties(new ParagraphStyleId { Val = "heading1" }), new Run(new Text("I'm the first header."))));
            ////var ipHeaderPart = ac322WordprocessingDocument.MainDocumentPart.AddNewPart<HeaderPart>("rId34");
            ////ipHeader.Save(ipHeaderPart);

            ////// Create alt chunk for IP annex
            ////var ipAltChunkId = "AltChunkId1";
            ////var ac322MainDocumentPart = ac322WordprocessingDocument.MainDocumentPart;
            ////var ipAltChunkPart = ac322MainDocumentPart.AddAlternativeFormatImportPart(
            ////    AlternativeFormatImportPartType.WordprocessingML,
            ////    ipAltChunkId);
            ////ipLocalDraftFileStream.Position = 0;
            ////ipAltChunkPart.FeedData(ipLocalDraftFileStream);

            ////// Add alt chunk to the end of the body.
            ////var ipAltChunk = new AltChunk();
            ////ipAltChunk.Id = ipAltChunkId;
            ////ac322MainDocumentPart
            ////    .Document
            ////    .Body
            ////    .InsertAfter(
            ////        ipAltChunk,
            ////        ac322MainDocumentPart.Document.Body.Elements().Last());

            ////// Save changes to memory stream.
            ////ac322MainDocumentPart.Document.Save();
            ////ac322WordprocessingDocument.Close();

            // Send to client.
            ac322Stream.Position = 0;
            return new FileStreamResult(
                ac322Stream,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document");
        }
    }
}
