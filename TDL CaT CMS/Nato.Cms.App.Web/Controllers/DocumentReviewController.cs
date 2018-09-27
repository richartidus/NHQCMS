using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.App.Web.Models.DocumentReview;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DGWM;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Workflows.Documents;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with the document review workflow for DGWM
    /// </summary>
    public class DocumentReviewController : CmsController
    {
        /// <summary>
        /// Notification service for sending out notifications to users within the system
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service for interaction with document permissions.
        /// </summary>
        private readonly ImsDocumentPermissionService _imsDocumentPermissionService;

        /// <summary>
        /// Service for interaction with <see cref="DgwmWorkflow"/> entities.
        /// </summary>
        private readonly DgwmWorkflowService _dgwmWorkflowService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentReviewController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="notificationService">Service to use for creating notifications</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="imsDocumentPermissionService">Service for interaction with document permissions.</param>
        /// <param name="dgwmWorkflowService">Service for interaction with <see cref="DgwmWorkflow"/> entities.</param>
        public DocumentReviewController(
            ILogger logger,
            UnitOfWork unitOfWork,
            INotificationService notificationService,
            IDocumentRevisionService documentRevisionService,
            ImsDocumentPermissionService imsDocumentPermissionService,
            DgwmWorkflowService dgwmWorkflowService)
            : base(logger, unitOfWork)
        {
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null.");
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException(nameof(documentRevisionService), "Cannot be null.");
            _imsDocumentPermissionService = imsDocumentPermissionService
                ?? throw new ArgumentNullException(nameof(imsDocumentPermissionService), "Cannot be null.");
            _dgwmWorkflowService = dgwmWorkflowService
                ?? throw new ArgumentNullException(nameof(dgwmWorkflowService), "Cannot be null.");
        }

        /// <summary>
        /// Return the Manage view for managing a document's workflow process
        /// </summary>
        /// <param name="id">Id of the workflow process to view</param>
        /// <returns>Manage view for managing a workflow process</returns>
        [HttpGet]
        public ActionResult Manage(int id)
        {
            ActionResult returnResult;
            try
            {
                var workflowProcess = GetWorkflowProcess(id);
                if (_imsDocumentPermissionService.CanManageReview(workflowProcess.Workflow.Document, GetCurrentUser()))
                {
                    if (workflowProcess.Workflow.State != DgwmWorkflowState.UnderReview
                        && workflowProcess.Workflow.State != DgwmWorkflowState.Closed
                        && workflowProcess.Workflow.State != DgwmWorkflowState.iHubPublishing)
                    {
                        returnResult = GetWorkflowAction(workflowProcess);
                    }
                    else
                    {
                        var viewModel = ConvertToProcessViewModel(workflowProcess, false, false);
                        returnResult = View(viewModel);
                    }
                }
                else
                {
                    ViewData["ErrorTitle"] = "Cannot Manage Review";
                    ViewData["ErrorMessage"] = "Cannot manage review workflow process. Ensure that you are a valid Originator or Action Officer.";
                    returnResult = View("ErrorAlert");
                }
            }
            catch (EntityNotFoundException)
            {
                ViewData["ErrorTitle"] = "Workflow Not Found";
                ViewData["ErrorMessage"] = "The requested workflow could not be found or does not exist.";
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Start the review process, and return a view containing the current review process
        /// </summary>
        /// <param name="id">Id of the document to start a review process for</param>
        /// <returns>View containing the current review process</returns>
        [HttpGet]
        public ActionResult Start(int id)
        {
            var returnResult = default(ActionResult);

            try
            {
                var document = GetRepository<ImsDocument>().Get(id);
                if (_imsDocumentPermissionService.CanStartReview(document, GetCurrentUser()))
                {
                    if (!HasDocumentGotWorkflow(document))
                    {
                        returnResult = StartWorkflow(document);
                    }
                    else
                    {
                        var workflow = GetWorkflowForDocument(document.Id);
                        var workflowProcess = new DgwmWorkflowProcess(workflow);
                        var returnAction = GetWorkflowAction(workflowProcess);
                        returnResult = returnAction;
                    }
                }
                else
                {
                    ViewData["ErrorTitle"] = "Cannot Start Review";
                    ViewData["ErrorMessage"] = "Cannot start review workflow process. Ensure the document is checked in and that you are a valid Originator or Action Officer.";
                    returnResult = View("ErrorAlert");
                }
            }
            catch (EntityNotFoundException)
            {
                ViewData["ErrorTitle"] = "Document Not Found";
                ViewData["ErrorMessage"] = "The requested document could not be found or does not exist.";
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for editing the review lines order and reviewers of a workflow process
        /// </summary>
        /// <param name="id">Id of the workflow to confirm review lines for</param>
        /// <returns>View for confirming the review lines</returns>
        [HttpGet]
        public ActionResult ConfirmReviewLines(int id)
        {
            var returnResult = default(ActionResult);
            try
            {
                var workflowProcess = GetWorkflowProcess(id);
                if (CurrentUserIsReviewerOfWorkflowProcess(workflowProcess))
                {
                    var documentIsInState = WorkflowIsInState(
                        workflowProcess.Workflow.Id,
                        DgwmWorkflowState.ConfirmingLines);

                    if (documentIsInState)
                    {
                        var viewModel = ConvertToProcessViewModel(workflowProcess, true, false);
                        returnResult = View(viewModel);
                    }
                    else
                    {
                        returnResult = GetWorkflowAction(workflowProcess);
                    }
                }
                else
                {
                    ViewData["ErrorTitle"] = "Permission Error";
                    ViewData["ErrorMessage"] = "You are not the reviewer of this workflow.";
                    returnResult = View("ErrorAlert");
                }

                return returnResult;
            }
            catch (EntityNotFoundException)
            {
                ViewData["ErrorTitle"] = "Workflow Not Found";
                ViewData["ErrorMessage"] = "The requested workflow could not be found or does not exist.";
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the confirmation modal for cancelling a review.
        /// </summary>
        /// <param name="id">The Id of the workflow to cancel.</param>
        /// <returns>Cancel workflow confirmation modal.</returns>
        [HttpGet]
        public ActionResult Cancel(int id)
        {
            var returnResult = default(ActionResult);
            Response.StatusCode = 400;
            var documentForWorkflow = UnitOfWork.GetRepository<DgwmWorkflow>().Get(id).Document;
            var currentUser = GetCurrentUser();
            if (_imsDocumentPermissionService.CanManageReview(documentForWorkflow, currentUser))
            {
                returnResult = PartialView("_ConfirmWorkflowCancellationModal", documentForWorkflow.Id);
                Response.StatusCode = 200;
            }
            else
            {
                ViewData["ErrorTitle"] = "Permission Error";
                ViewData["ErrorMessage"] = "You do not have permission to cancel this workflow.";
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for cancelling a review workflow.
        /// </summary>
        /// <param name="id">The Id of the document to get the workflow for.</param>
        /// <returns>A redirect action to the document details page.</returns>
        [HttpPost]
        public ActionResult CancelWorkflow(int id)
        {
            var returnResult = default(ActionResult);
            Response.StatusCode = 400;
            var workflow = UnitOfWork.GetRepository<DgwmWorkflow>().Get()
                .SingleOrDefault(dgwm => dgwm.Document.Id == id);
            var documentForWorkflow = UnitOfWork.GetRepository<ImsDocument>().Get(id);
            var currentUser = GetCurrentUser();
            if (_imsDocumentPermissionService.CanManageReview(documentForWorkflow, currentUser) &&
                workflow != null)
            {
                _dgwmWorkflowService.Delete(workflow.Id);
                documentForWorkflow.Revisions.First().SetToDraft();
                UnitOfWork.GetRepository<ImsDocument>().Save(documentForWorkflow);
                Response.StatusCode = 200;
                ProvideFeedback(
                    MessageType.Success,
                    "Successfully cancelled review workflow.");
            }
            else if (workflow != null)
            {
                throw new WorkflowInvalidOperationException("Only the Originator or an Action Officer can cancel a workflow.");
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for editing the review lines
        /// </summary>
        /// <param name="id">Id of the workflow to edit review lines for</param>
        /// <returns>View for editing hte review lines</returns>
        [HttpGet]
        public ActionResult EditReviewLines(int id)
        {
            var returnResult = default(ActionResult);
            try
            {
                var workflowProcess = GetWorkflowProcess(id);
                if (CurrentUserIsReviewerOfWorkflowProcess(workflowProcess))
                {
                    var workflowIsInState = WorkflowIsInState(
                        workflowProcess.Workflow.Id,
                        DgwmWorkflowState.UnderReview);
                    if (workflowIsInState)
                    {
                        var viewModel = ConvertToProcessViewModel(workflowProcess, true, false);

                        ModelState.Clear();
                        returnResult = View(viewModel);
                    }
                    else
                    {
                        returnResult = GetWorkflowAction(workflowProcess);
                    }
                }
                else
                {
                    ViewData["ErrorTitle"] = "Permission Error";
                    ViewData["ErrorMessage"] = "You are not the reviewer of this workflow.";
                    returnResult = View("ErrorAlert");
                }
            }
            catch (EntityNotFoundException ex)
            {
                Logger.Error(ex.Message);
                ViewData["ErrorTitle"] = "Workflow not found";
                ViewData["ErrorMessage"] = "The requested workflow";
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Post action for the editing of review lines. User will be
        /// </summary>
        /// <param name="viewModel">The view model to edit the review lines for.</param>
        /// <returns>View.</returns>
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult EditReviewLines(DgwmWorkflowProcessViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var workflowProcess = ConvertToDgwmWorkflowProcess(viewModel);
            try
            {
                GetRepository<DgwmWorkflow>().Save(workflowProcess.Workflow);
                returnResult = RedirectToAction("Manage", new { @id = viewModel.WorkFlowId });
            }
            catch (EntityException ex)
            {
                Logger.Error(ex.Message);
                var errorViewModel = ConvertToProcessViewModel(workflowProcess, true, false);
                returnResult = View("EditReviewLines", errorViewModel);
            }

            return returnResult;
        }

        /// <summary>
        /// Post action for confirming review lines. User will be navigated to the Manage view upon
        /// confirmation of the review lines
        /// </summary>
        /// <param name="viewModel">View model returned from the server</param>
        /// <returns>View for confirming view lines</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmReviewLines(DgwmWorkflowProcessViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var workflowProcess = ConvertToDgwmWorkflowProcess(viewModel);
            var repo = GetRepository<DgwmWorkflow>();
            var transaction = repo.BeginTransaction();
            var defaultActiveReviewer = GetDefaultActiveReviewer(viewModel);

            if (defaultActiveReviewer == null)
            {
                // Validation to guarantee at least two users are selected
                var errorViewModel = ConvertToProcessViewModel(workflowProcess, true, true);
                ModelState.AddModelError(
                    "No Reviewers",
                    "Please select an additional reviewer to allow review process.");
                returnResult = View("ConfirmReviewLines", errorViewModel);
            }
            else
            {
                try
                {
                    workflowProcess.ChangeState(DgwmWorkflowState.UnderReview);
                    repo.Save(workflowProcess.Workflow);
                    var tempModel = ConvertToProcessViewModel(workflowProcess, false, false);
                    defaultActiveReviewer = GetDefaultActiveReviewer(tempModel);
                    workflowProcess.AssignActiveReviewer(defaultActiveReviewer.ReviewLineID);

                    // Assigns next active reviewer
                    repo.Save(workflowProcess.Workflow);
                    transaction.Commit();
                    NotifyReviewerAndOriginator(workflowProcess.Workflow);
                    returnResult = RedirectToAction("Manage", new { @id = viewModel.WorkFlowId });
                }
                catch (EntityException ex)
                {
                    transaction.Rollback();
                    Logger.Error(ex.Message);
                    var errorViewModel = ConvertToProcessViewModel(workflowProcess, true, true);
                    returnResult = View("ConfirmReviewLines", errorViewModel);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Increase a Review Line's order within a list of Review lines in a workflow
        /// </summary>
        /// <param name="orderNumber">The Id of the review line to increase order for</param>
        /// <param name="process">The workflow that the review line is included within</param>
        /// <returns>Partial view containing the updated list of review lines</returns>
        [ValidateAjaxAntiForgeryToken]
        [HttpPost]
        public PartialViewResult IncreaseReviewLineOrder(int orderNumber, DgwmWorkflowProcessViewModel process)
        {
            var workflowProcess = ConvertToDgwmWorkflowProcess(process);
            if (CurrentUserIsReviewerOfWorkflowProcess(workflowProcess))
            {
                var reviewLine =
                    workflowProcess.Workflow.ReviewerLines.Where(m => m.Order == orderNumber).FirstOrDefault();
                if (reviewLine != null)
                {
                    workflowProcess.IncreaseReviewLineOrder(reviewLine.Order);
                    var viewModel = ConvertToProcessViewModel(workflowProcess, true, false);
                    ModelState.Clear();
                    return PartialView("DisplayTemplates/_EditReviewLines", viewModel);
                }
                else
                {
                    throw new NullReferenceException(
                        string.Format("Review Line with an order value of {0} could not be found.", orderNumber));
                }
            }
            else
            {
                throw new AccessViolationException("User is not the current reviewer of the workflow.");
            }
        }

        /// <summary>
        /// Decrease a Review Line's order within a list of Review Lines in a workflow.
        /// </summary>
        /// <param name="orderNumber">The current order number of the review line to increase.</param>
        /// <param name="process">The workflow that the review line is included within.</param>
        /// <returns>Partial view containing the updated list of review lines.</returns>
        [ValidateAjaxAntiForgeryToken]
        [HttpPost]
        public PartialViewResult DecreaseReviewLineOrder(int orderNumber, DgwmWorkflowProcessViewModel process)
        {
            var workflowProcess = ConvertToDgwmWorkflowProcess(process);
            if (CurrentUserIsReviewerOfWorkflowProcess(workflowProcess))
            {
                var reviewLine =
                    workflowProcess.Workflow.ReviewerLines.FirstOrDefault(m => m.Order == orderNumber);
                if (reviewLine != null)
                {
                    workflowProcess.DecreaseReviewerOrder(reviewLine.Order);
                    var viewModel = ConvertToProcessViewModel(workflowProcess, true, false);
                    ModelState.Clear();
                    return PartialView("DisplayTemplates/_EditReviewLines", viewModel);
                }
                else
                {
                    throw new NullReferenceException(
                        $"Review Line with an order value of {orderNumber} could not be found.");
                }
            }
            else
            {
                throw new AccessViolationException("User is not the current reviewer of the workflow.");
            }
        }

        /// <summary>
        /// Gets a modal to retract the current reviewer.
        /// </summary>
        /// <param name="workflowToRetractInId">ID of the workflow to retract within.</param>
        /// <returns>Confirmation modal to retract review.</returns>
        [HttpGet]
        [RequireUserCanRetractWorkflow("workflowToRetractInId")]
        public PartialViewResult RetractReviewModal(int workflowToRetractInId)
        {
            var workflowToRetractIn = GetRepository<DgwmWorkflow>().Get(workflowToRetractInId);
            return PartialView("_RetractReviewModal", new RetractReviewViewModel(workflowToRetractIn));
        }

        /// <summary>
        /// Gets a modal to retract the current reviewer.
        /// </summary>
        /// <param name="viewModel">Details of the workflow to retract within.</param>
        /// <returns>Empty OK on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireUserCanRetractWorkflow(nameof(RetractReviewViewModel.WorkflowToRetractInId))]
        public ActionResult RetractReviewModal(RetractReviewViewModel viewModel)
        {
            var workflow = GetRepository<DgwmWorkflow>().Get(viewModel.WorkflowToRetractInId);

            // Retract the review.
            var workflowProcess = new DgwmWorkflowProcess(workflow);
            workflowProcess.RetractReview();

            // Save the changes and return empty OK so the client knows of success.
            GetRepository<DgwmWorkflow>().Save(workflow);
            return new EmptyResult();
        }

        /// <summary>
        /// Provides a vote on a specific review line
        /// </summary>
        /// <param name="viewModel">
        /// The view model returned from the view
        /// </param>
        [ValidateAntiForgeryToken]
        public void Vote(DgwmWorkflowProcessViewModel viewModel)
        {
            var returnModel = default(DgwmWorkflowProcessViewModel);
            var domainModel = ConvertToDgwmWorkflowProcess(viewModel);

            if (domainModel.Workflow.State == DgwmWorkflowState.UnderReview ||
                domainModel.Workflow.State == DgwmWorkflowState.iHubPublishing)
            {
                var currentLine = domainModel.GetCurrentViewLine();
                if (!string.IsNullOrEmpty(viewModel.Comment))
                {
                    viewModel.Comment = viewModel.Comment + " [" + viewModel.Decision + "]";
                    var comment = new DgwmWorkflowComment(viewModel.Comment, GetCurrentUser());
                    currentLine.Comments.Add(comment);
                }

                if (currentLine != null)
                {
                    var currentUser = GetCurrentUser();
                    if ((UserIsIniHub() && domainModel.Workflow.State == DgwmWorkflowState.iHubPublishing) ||
                        currentLine.Reviewer.Id == currentUser.Id)
                    {
                        if (!DocumentCheckedOutToUser(domainModel.Workflow.Document))
                        {
                            switch (viewModel.Decision)
                            {
                                case "Approved":
                                    returnModel = Approve(domainModel);
                                    break;

                                case "Rejected":
                                    returnModel = Reject(viewModel.SelectReviewerId, domainModel);
                                    break;
                                case "Published":
                                    returnModel = Publish(domainModel.Workflow.Id, domainModel);
                                    break;
                            }
                        }
                        else
                        {
                            returnModel = ConvertToProcessViewModel(domainModel, false, false);
                            returnModel.Message = new ProcessViewModelMessage(
                                MessageType.Error,
                                "Cannot progress workflow - Please discard or check in the document.");
                        }
                    }
                    else
                    {
                        throw new AccessViolationException("User is not the current reviewer.");
                    }
                }
            }

            TempData["Message"] = returnModel?.Message;
        }

        /// <summary>
        /// Add a contributer to a workflow
        /// </summary>
        /// <param name="viewModel">View model containing details to add a contributer from</param>
        [HttpPost]
        public void AddContributer(DgwmNewContributerViewModel viewModel)
        {
            var returnMessage = default(ProcessViewModelMessage);
            try
            {
                var workflowProcess = GetWorkflowProcess(viewModel.WorkflowId);
                var contributerToAdd = GetRepository<User>().Get(viewModel.ContributerId);

                if (ContributerIsValid(contributerToAdd) && CurrentUserIsReviewerOfWorkflowProcess(workflowProcess))
                {
                    workflowProcess.AddContributer(contributerToAdd);
                    GetRepository<DgwmWorkflow>().Save(workflowProcess.Workflow);
                    NotifyNewContributerAndOriginator(workflowProcess.Workflow, contributerToAdd);
                    returnMessage = new ProcessViewModelMessage(
                        MessageType.Success,
                        "Contributor added successfully.");
                }
            }
            catch (Exception ex)
            {
                var reference = Logger.LogUnhandledException(ex);
                returnMessage = new ProcessViewModelMessage(
                    MessageType.Error,
                    $"An error occurred adding a contributor. Please contact your system administrator. Error Reference - {ex.Message}");
            }

            TempData["Message"] = returnMessage;
        }

        /// <summary>
        /// Retrieve the partial view for adding a contributer to the workflow
        /// </summary>
        /// <param name="workflowId">Workflow to add the contributer to</param>
        /// <returns>Partial view for adding a contributer</returns>
        [HttpPost]
        public ActionResult GetAddContributerPartialView(int workflowId)
        {
            var returnPartial = default(ActionResult);
            try
            {
                var workflow = GetRepository<DgwmWorkflow>().Get(workflowId);
                var model = new DgwmNewContributerViewModel(workflowId) { Contributers = GetPossibleReviewers() };
                returnPartial = PartialView("_AddContributerContent", model);
            }
            catch (EntityNotFoundException)
            {
                Logger.Error("Error finding workflow with id " + workflowId);
                ViewData["ErrorTitle"] = "Workflow Not Found";
                ViewData["ErrorMessage"] = "The requested workflow could not be found or does not exist.";
                returnPartial = View("ErrorAlert");
            }

            return returnPartial;
        }

        public PartialViewResult AddComment(int id)
        {
            var viewModel = new DgwmCommentViewModel
            {
                ReviewLineId = id
            };

            return PartialView("_AddComment", viewModel);
        }

        /// <summary>
        /// Save a comment against a workflow line. Does not save the comment is the comment is empty
        /// </summary>
        /// <param name="viewModel">Containing the review line id and the comment content</param>
        /// <returns>Back to the manage screen that the user was on</returns>
        [ValidateAntiForgeryToken]
        public RedirectToRouteResult SaveComment(DgwmCommentViewModel viewModel)
        {
            var comment = new DgwmWorkflowComment(viewModel.Comment, GetCurrentUser());
            var reviewLine = GetRepository<DgwmWorkflowReviewLine>().Get(viewModel.ReviewLineId);
            reviewLine.Comments.Add(comment);
            var workFlow =
                GetRepository<DgwmWorkflow>().Get(w => w.ReviewerLines.Any(r => r.Id == reviewLine.Id)).FirstOrDefault();

            // Check if the user is part of the iHubPublishing
            var userCanAddComment = false;
            var currentUserId = GetCurrentUser().Id;
            if (reviewLine.ReviewerType == DgwmReviewerType.IHubPublishing)
            {
                userCanAddComment = GetRepository<CmsGlobalRole>().Get(user => user.Id == currentUserId).Any();
            }
            else
            {
                userCanAddComment = reviewLine.Reviewer.Id == currentUserId;
            }

            if (!string.IsNullOrEmpty(viewModel.Comment)
                && reviewLine.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing
                && userCanAddComment)
            {
                GetRepository<DgwmWorkflowReviewLine>().Save(reviewLine);
            }

            return RedirectToAction("Manage", "DocumentReview", new { Id = workFlow.Id });
        }

        /// <summary>
        /// Remove a comment from the review line.
        /// </summary>
        /// <param name="id">
        /// Id of the comment to remove
        /// </param>
        /// <param name="userId">
        /// Id of the user making the request to delete the comment (users can only delete their own comments)
        /// </param>
        [ValidateAntiForgeryToken]
        public void RemoveComment(int id, int userId)
        {
            var reviewLine =
                GetRepository<DgwmWorkflowReviewLine>()
                    .Get(r => r.Comments.Any(c => c.Id == id))
                    .FirstOrDefault();
            if (GetCurrentUser().Id == userId)
            {
                var comment = reviewLine.Comments.FirstOrDefault(c => c.Id == id);
                if (comment != null)
                {
                    reviewLine.Comments.Remove(comment);
                    GetRepository<DgwmWorkflowReviewLine>().Save(reviewLine);
                }
            }
        }

        public PartialViewResult AddContributerTemporary(DgwmWorkflowProcessViewModel processViewModel)
        {
            var workflowProcess = ConvertToDgwmWorkflowProcess(processViewModel);
            try
            {
                workflowProcess.AddContributerReviewLine();
            }
            catch (Exception ex)
            {
                Logger.LogUnhandledException(ex);
            }

            var viewModel = ConvertToProcessViewModel(workflowProcess, true, false);
            ModelState.Clear();
            return PartialView("DisplayTemplates/_EditReviewLines", viewModel);
        }

        /// <summary>
        /// Starts a work flow for the IMS document
        /// </summary>
        /// <param name="document">Document</param>
        /// <returns>Result of the action</returns>
        private ActionResult StartWorkflow(ImsDocument document)
        {
            ActionResult returnResult;

            if (GlobalRolesNotConfigured())
            {
                returnResult = GenerateErrorView(
                    "Global Roles Not Configured",
                    "Global CMS Roles have not been fully configured. Please make sure that all Global Roles have users associated.");
            }
            else if (DocumentCheckedOutToUser(document))
            {
                returnResult = GenerateErrorView(
                    "Error Starting Review",
                    "An Error occurred starting the work flow process. The document is currently checked out to you. Please discard or check in the document.");
            }
            else if (DocumentNotInDraft(document))
            {
                returnResult = GenerateErrorView(
                    "Error Starting Review",
                    "An error occurred starting the work flow process. The document is not in draft.");
            }
            else
            {
                returnResult = InitialiseWorkflowToConfirmingReviewLines(document);
            }

            return returnResult;
        }

        /// <summary>
        /// Initialise a work flow to the confirming review lines state
        /// </summary>
        /// <param name="document">Document to set up work flow on </param>
        /// <returns>Action result</returns>
        private ActionResult InitialiseWorkflowToConfirmingReviewLines(ImsDocument document)
        {
            ActionResult returnResult;
            var repo = GetRepository<DgwmWorkflow>();
            using (var transaction = repo.BeginTransaction())
            {
                try
                {
                    var globalRoles = GetRepository<CmsGlobalRole>().Get(m => m.Role != GlobalRole.iHubPublishing);

                    var newWorkflow = new DgwmWorkflowProcess(document, GetCurrentUser());
                    newWorkflow.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
                    newWorkflow.ChangeState(DgwmWorkflowState.ConfirmingLines);
                    newWorkflow.Workflow.SequenceState = ReviewSequenceState.DefaultSequence;
                    repo.Save(newWorkflow.Workflow);
                    document.GetUnpublishedRevision().SetToUnderReview();
                    GetRepository<Revision>().Save(document.GetUnpublishedRevision());
                    transaction.Commit();
                    returnResult = RedirectToAction("ConfirmReviewLines", new { id = newWorkflow.Workflow.Id });
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    returnResult = GenerateErrorView(
                        "Error Starting Review",
                        "An error occurred starting the work flow process.");
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Generates error view using the provided details
        /// </summary>
        /// <param name="title">Title of the error page</param>
        /// <param name="message">Message to be displayed</param>
        /// <returns>Configured view</returns>
        private ActionResult GenerateErrorView(string title, string message)
        {
            ViewData["ErrorTitle"] = title;
            ViewData["ErrorMessage"] = message;
            return View("ErrorAlert");
        }

        /// <summary>
        /// Determines if the document is in draft or not
        /// </summary>
        /// <param name="document">Document to check</param>
        /// <returns>Result of query</returns>
        private bool DocumentNotInDraft(Document document)
        {
            var draftRevision = document.GetUnpublishedRevision();
            return draftRevision.Status != RevisionStatus.Draft;
        }

        /// <summary>
        /// Query function that determines if all global roles are configured in the system
        /// </summary>
        /// <returns>Result of query</returns>
        private bool GlobalRolesNotConfigured()
        {
            var rolesNotConfigured = false;

            var globalRoles = GetRepository<CmsGlobalRole>().Get();

            // Check to ensure only one user exists for each role.
            if (globalRoles.SingleOrDefault(globalRole => globalRole.Role == GlobalRole.DeputyDirector) == null)
            {
                rolesNotConfigured = true;
            }

            if (globalRoles.SingleOrDefault(globalRole => globalRole.Role == GlobalRole.Dgims) == null)
            {
                rolesNotConfigured = true;
            }

            if (globalRoles.SingleOrDefault(globalRole => globalRole.Role == GlobalRole.Director) == null)
            {
                rolesNotConfigured = true;
            }

            if (globalRoles.SingleOrDefault(globalRole => globalRole.Role == GlobalRole.NationalCoViceChairman) == null)
            {
                rolesNotConfigured = true;
            }

            // iHub Publishing can have many users, so check for any instead of checking for single.
            if (globalRoles.Any(globalRole => globalRole.Role == GlobalRole.iHubPublishing) == false)
            {
                rolesNotConfigured = true;
            }

            return rolesNotConfigured;
        }

        /// <summary>
        /// Return the relevant controller action for a workflow process object
        /// </summary>
        /// <param name="workflowprocess">Workflow process to determine action for</param>
        /// <returns>Action result for the workflow process</returns>
        private ActionResult GetWorkflowAction(DgwmWorkflowProcess workflowprocess)
        {
            var actionResult = default(ActionResult);
            switch (workflowprocess.Workflow.State)
            {
                case DgwmWorkflowState.ConfirmingLines:
                    actionResult = RedirectToAction("ConfirmReviewLines", new { @id = workflowprocess.Workflow.Id });
                    break;
                case DgwmWorkflowState.UnderReview:
                case DgwmWorkflowState.iHubPublishing:
                case DgwmWorkflowState.Closed:
                    actionResult = RedirectToAction("Manage", new { @id = workflowprocess.Workflow.Id });
                    break;
            }

            return actionResult;
        }

        /// <summary>
        /// Notify the new contributer and teh originator of the contributer's addition to the workflow review process.
        /// </summary>
        /// <param name="workflow">Workflow to send email from</param>
        /// <param name="contributer">Contributer to send email for</param>
        private void NotifyNewContributerAndOriginator(DgwmWorkflow workflow, User contributer)
        {
            var workflowFromDb = GetRepository<DgwmWorkflow>().Get(workflow.Id);
            var originatorUserId = workflowFromDb.GetOriginatorUser();
            var originatorUser = GetRepository<User>().Get(originatorUserId.Value);
            var document = GetRepository<Document>().Get(workflowFromDb.Document.Id);
            var contributerUser = GetRepository<User>().Get(contributer.Id);

            var contributerMessage =
                $"You have been added as a Contributor for document {document.DocumentName} by {UserHelper.GetFullUserName(GetCurrentUser())}.";
            SendEmailAndNotification(contributerMessage, contributerUser, workflow);

            var originatorMessage =
                $"{UserHelper.GetFullUserName(contributerUser)} has been added by {UserHelper.GetFullUserName(GetCurrentUser())} as a Contributor for document {document.DocumentName}.";
            SendEmailAndNotification(originatorMessage, originatorUser, workflow);
        }

        /// <summary>
        /// Notify appropriate users of the system that activity has occurred
        /// </summary>
        private void NotifyReviewerAndOriginator(DgwmWorkflow workflow)
        {
            var workflowFromDb = GetRepository<DgwmWorkflow>().Get(workflow.Id);
            var originatorUserId = workflowFromDb.GetOriginatorUser();
            var originatorUser = GetRepository<User>().Get(originatorUserId.Value);
            var document = GetRepository<Document>().Get(workflowFromDb.Document.Id);
            if (workflow.State != DgwmWorkflowState.Closed)
            {
                SendEmailAndNotification(
                    $"New activity on the workflow review for document {document.DocumentName}",
                    originatorUser,
                    workflowFromDb);

                if (workflow.State != DgwmWorkflowState.iHubPublishing)
                {
                    var currentReviewerFromRepo = workflowFromDb.GetReviewingReviewLine().Reviewer;
                    SendEmailAndNotification(
                        $"Document {document.DocumentName} is ready for your approval",
                        currentReviewerFromRepo,
                        workflowFromDb);
                }
                else
                {
                    foreach (var user in GetIHubUsers())
                    {
                        SendEmailAndNotification(
                            $"Document {document.DocumentName} is ready for your approval.",
                            user,
                            workflowFromDb);
                    }
                }
            }
            else
            {
                SendEmailAndNotification(
                    $"The review workflow has finished and is now closed for document {document.DocumentName}",
                    originatorUser,
                    workflowFromDb);

                foreach (var user in GetIHubUsers())
                {
                    SendEmailAndNotification(
                        $"The review workflow has finished and is now closed for document {document.DocumentName}",
                        user,
                        workflowFromDb);
                }
            }
        }

        /// <summary>
        /// Return a list of iHub Users
        /// </summary>
        /// <returns></returns>
        private IEnumerable<User> GetIHubUsers()
        {
            var iHubUsers = GetRepository<CmsGlobalRole>()
                .Get(m => m.Role == GlobalRole.iHubPublishing)
                .Select(r => GetRepository<User>().Get(r.UserId.Value));
            return iHubUsers;
        }

        /// <summary>
        /// Email a user with a message
        /// </summary>
        /// <param name="message">Body of the email and notification.</param>
        /// <param name="user">User to send notification to.</param>
        /// <param name="workflow">Workflow being processed.</param>
        private void SendEmailAndNotification(string message, User user, DgwmWorkflow workflow)
        {
            _notificationService.SendNotification(
                user,
                workflow.GetGroup(),
                Notification.Categories.Action,
                message,
                "DocumentReview",
                "Manage",
                workflow.Id);
        }

        /// <summary>
        /// Publish a document that is attached to a workflow
        /// </summary>
        /// <param name="id">Id of the workflow to publish the document for.</param>
        /// <param name="domainModel">Current workflowProcess.</param>
        private DgwmWorkflowProcessViewModel Publish(int id, DgwmWorkflowProcess domainModel)
        {
            var returnModel = default(DgwmWorkflowProcessViewModel);
            var workflowProcess = GetWorkflowProcess(id);
            var documentWorkflowFactory = DocumentWorkflowFactory.GetDocumentWorkflow(
                UnitOfWork,
                workflowProcess.Workflow.Document,
                _documentRevisionService);

            try
            {
                var document = domainModel.Workflow.Document;

                if (document.ActionType == ImsDocumentActionType.None || (document.ActionType != ImsDocumentActionType.None && document.EndOfCommentOrSilence < DateTime.UtcNow))
                {
                    // Document is not under silence / comment period, or period has passed. Immediately publish.
                    documentWorkflowFactory.Publish(GetCurrentUser());
                }
                else
                {
                    // Document is under silence / comment period. Update status but don't actually publish.
                    // This allows originators to be able to choose when to publish the document.
                    document.GetUnpublishedRevision().SetToApprovedForComments();
                    GetRepository<ImsDocument>().Save(document);
                }

                workflowProcess.ProgressWorkflow();
                GetRepository<DgwmWorkflow>().Save(workflowProcess.Workflow);
                returnModel = ConvertToProcessViewModel(domainModel, false, false);
                returnModel.Message = new ProcessViewModelMessage(
                    MessageType.Success,
                    "Successfully published document.");
                try
                {
                    NotifyReviewerAndOriginator(workflowProcess.Workflow);
                }
                catch (Exception)
                {
                    returnModel = ConvertToProcessViewModel(domainModel, false, false);
                    returnModel.Message = new ProcessViewModelMessage(
                        MessageType.Error,
                        "Error sending mail. Document has been successfully published.");
                }
            }
            catch (Exception ex)
            {
                var errorReference = Logger.LogUnhandledException(ex);
                returnModel = ConvertToProcessViewModel(domainModel, false, false);
                returnModel.Message = new ProcessViewModelMessage(
                    MessageType.Error,
                    string.Format(
                        "Error publishing document. Please contact your system administrator. Error Reference - {0}",
                        errorReference));
            }

            return returnModel;
        }

        /// <summary>
        /// Return a boolean value as to whether the current user is within the iHubPublishing roles
        /// </summary>
        /// <returns>Boolean value as to whether the current user is within the iHubPublishing roles</returns>
        private bool UserIsIniHub()
        {
            var users = GetRepository<CmsGlobalRole>()
                .Get(m => m.Role == GlobalRole.iHubPublishing)
                .Select(r => GetRepository<User>().Get(r.UserId.Value));
            return users.Any(m => m.Id == GetCurrentUser().Id);
        }

        /// <summary>
        /// Approve a review line
        /// </summary>
        /// <param name="domainModel">Domain model to approve review line for</param>
        /// <returns>A view model with success or fail message</returns>
        private DgwmWorkflowProcessViewModel Approve(DgwmWorkflowProcess domainModel)
        {
            var repo = GetRepository<DgwmWorkflow>();

            var returnModel = default(DgwmWorkflowProcessViewModel);
            try
            {
                if (domainModel.Workflow.SequenceState == ReviewSequenceState.RejectedToPoint)
                {
                    domainModel.Workflow.SequenceState = ReviewSequenceState.DefaultSequence;
                }

                if (domainModel.ActionType == ReviewActionType.SendToRejector)
                {
                    var nextReviewerId = domainModel
                        .Workflow
                        .ReviewerLines
                        .OrderBy(line => line.Order)
                        .First(line => line.ReviewLineState == DgwmWorkflowReviewLineState.Rejected)
                        .Id;
                    domainModel.StartReviewSequenceFromSelectedReviewer(nextReviewerId);
                }
                else if (domainModel.ActionType == ReviewActionType.StartReviewSequenceFromSelectedReviewer)
                {
                    if (domainModel.SelectedReviewer.HasValue)
                    {
                        domainModel.StartReviewSequenceFromSelectedReviewer(domainModel.SelectedReviewer.Value);
                    }
                    else
                    {
                        throw new ArgumentNullException(nameof(DgwmWorkflowProcess.SelectedReviewer), "Please select the next review to start the review process from.");
                    }
                }
                else if (domainModel.ActionType == ReviewActionType.SendToNextReviewer)
                {
                    domainModel.ProgressWorkflow();
                }

                repo.Save(domainModel.Workflow);
                returnModel = ConvertToProcessViewModel(domainModel, false, false);
                returnModel.Message = new ProcessViewModelMessage(
                    MessageType.Success,
                    "Successfully approved.");
                try
                {
                    NotifyReviewerAndOriginator(domainModel.Workflow);
                }
                catch (Exception)
                {
                    returnModel = ConvertToProcessViewModel(domainModel, false, false);
                    returnModel.Message = new ProcessViewModelMessage(
                        MessageType.Error,
                        "Error sending mail. Document has been successfully approved.");
                }
            }
            catch (Exception ex)
            {
                var errorReference = Logger.LogUnhandledException(ex);
                returnModel = ConvertToProcessViewModel(domainModel, false, false);
                returnModel.Message = new ProcessViewModelMessage(
                    MessageType.Error,
                    $"Error publishing document. Please contact your system administrator. Error Reference - {errorReference}");
            }

            return returnModel;
        }

        /// <summary>
        /// Reject a review line
        /// </summary>
        /// <param name="reviewLineId">Review line to reject</param>
        /// <param name="domainModel">Domain model to retrieve information from</param>
        /// <returns>view model to return with message stating wether the rejectiong was successful</returns>
        private DgwmWorkflowProcessViewModel Reject(int? reviewLineId, DgwmWorkflowProcess domainModel)
        {
            var returnModel = default(DgwmWorkflowProcessViewModel);
            if (reviewLineId.HasValue)
            {
                var reviewLine = domainModel.Workflow.ReviewerLines.FirstOrDefault(rl => rl.Id == reviewLineId.Value);
                if (reviewLine != null)
                {
                    try
                    {
                        domainModel.RegressWorkflow(reviewLineId.Value);
                        domainModel.Workflow.SequenceState = ReviewSequenceState.RejectedToPoint;
                        GetRepository<DgwmWorkflow>().Save(domainModel.Workflow);
                        returnModel = ConvertToProcessViewModel(domainModel, false, false);
                        returnModel.Message = new ProcessViewModelMessage(MessageType.Success, "Successfully rejected.");
                        try
                        {
                            NotifyReviewerAndOriginator(domainModel.Workflow);
                        }
                        catch (Exception)
                        {
                            returnModel = ConvertToProcessViewModel(domainModel, false, false);
                            returnModel.Message = new ProcessViewModelMessage(
                                MessageType.Error,
                                "Error sending mail. Document has been successfully rejected.");
                        }
                    }
                    catch (Exception ex)
                    {
                        var errorReference = Logger.LogUnhandledException(ex);
                        returnModel = ConvertToProcessViewModel(domainModel, false, false);
                        returnModel.Message = new ProcessViewModelMessage(
                            MessageType.Error,
                            $"Error publishing document. Please contact your system administrator. Error Reference - {errorReference}");
                    }
                }
                else
                {
                    throw new AccessViolationException("Review Line is not part of the workflow in review.");
                }
            }

            return returnModel;
        }

        /// <summary>
        /// Return a WorkflowProcess object from a workflow Id
        /// </summary>
        /// <param name="workflowId">Id of the workflow to construct a workflow process from</param>
        /// <returns>Workflow process, derived from the workflow id provided</returns>
        private DgwmWorkflowProcess GetWorkflowProcess(int workflowId)
        {
            var workflow = GetRepository<DgwmWorkflow>().Get(workflowId);
            var workflowProcess = new DgwmWorkflowProcess(workflow);
            return workflowProcess;
        }

        /// <summary>
        /// Convert a workflow process to a view model, using the converter classes
        /// </summary>
        /// <param name="process">Process to convert to a view model</param>
        /// <param name="editView">Boolean value as to whether the model should prompt the view to be editable</param>
        /// <param name="editAllReviewers">Boolean value as to whether the model should allow the editing of all users</param>
        /// <returns>View model, derived from the workflow process provided</returns>
        private DgwmWorkflowProcessViewModel ConvertToProcessViewModel(
            DgwmWorkflowProcess process,
            bool editView,
            bool editAllReviewers)
        {
            var converter = new DgwmWorkflowProcessConverter(UnitOfWork, GetCurrentUser());
            var userIsActiveReviewer = converter.UserIsActiveReviewer(process, GetCurrentUser());
            var viewModel = converter.ToViewModel(process, editView, userIsActiveReviewer);
            viewModel.EditableReviewLines = GetEditableReviewLines(viewModel);

            foreach (var line in viewModel.ReviewLines)
            {
                if (viewModel.EditableReviewLines.Contains(line.ReviewLineID) || editAllReviewers)
                {
                    line.EditReviewer = true;
                }
            }

            var firstEditableReviewLine = viewModel.ReviewLines.FirstOrDefault(l => l.EditReviewer);
            if (firstEditableReviewLine != null)
            {
                firstEditableReviewLine.AllowIncreaseOrder = false;
            }

            var lastEditableReviewLine = viewModel.ReviewLines.LastOrDefault(l => l.EditReviewer);
            if (lastEditableReviewLine != null)
            {
                lastEditableReviewLine.AllowDecreaseOrder = false;
            }

            viewModel.SequenceContext = BuildSequenceContext(viewModel);

            return viewModel;
        }

        /// <summary>
        /// Return the editable review lines, editable meaning that the order is greater than
        /// The line being reviewed.
        /// </summary>
        /// <param name="model">Model containing the existing review lines</param>
        /// <returns>A list of editable review line ids</returns>
        private List<int> GetEditableReviewLines(DgwmWorkflowProcessViewModel model)
        {
            var reviewLines = new List<int>();
            if (model.State == DgwmWorkflowState.ConfirmingLines)
            {
                foreach (var line in model.ReviewLines)
                {
                    if (line.ReviewerType != DgwmReviewerType.Originator &&
                        line.ReviewerType != DgwmReviewerType.IHubPublishing)
                    {
                        reviewLines.Add(line.ReviewLineID);
                    }
                }
            }
            else
            {
                if (model.IsActiveReviewer)
                {
                    var currentReviewLine =
                        model.ReviewLines.FirstOrDefault(
                            l => l.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing);
                    if (currentReviewLine != null)
                    {
                        foreach (var line in model.ReviewLines)
                        {
                            if (line.Order > currentReviewLine.Order)
                            {
                                if (line.ReviewerType != DgwmReviewerType.IHubPublishing)
                                {
                                    reviewLines.Add(line.ReviewLineID);
                                }
                            }
                        }
                    }
                }
            }

            foreach (var line in model.ReviewLines)
            {
                line.CurrentUser = GetCurrentUser();
            }

            model.CurrentUser = GetCurrentUser();

            return reviewLines;
        }

        /// <summary>
        /// Convert a view model to a domain model
        /// </summary>
        /// <param name="viewModel">View model to convert to a domain model</param>
        /// <returns>Domain model, derived from the view model provided</returns>
        private DgwmWorkflowProcess ConvertToDgwmWorkflowProcess(DgwmWorkflowProcessViewModel viewModel)
        {
            var converter = new DgwmWorkflowProcessConverter(UnitOfWork, GetCurrentUser());
            var domainModel = converter.ToDomainModel(viewModel);
            return domainModel;
        }

        /// <summary>
        /// Retrieve an open workflow, if it exists, from a document id
        /// </summary>
        /// <param name="documentId">Document Id to retrieve a workflow for</param>
        /// <returns>Workflow object for the document id</returns>
        private DgwmWorkflow GetWorkflowForDocument(int documentId)
        {
            var workflow =
                GetRepository<DgwmWorkflow>()
                    .Get(w => w.Document.Id == documentId && w.State != DgwmWorkflowState.Closed)
                    .FirstOrDefault();
            return workflow;
        }

        /// <summary>
        /// Return the default active reviewer - the first reviewer after the originator - id from a view model
        /// </summary>
        /// <param name="viewModel">View model to retrieve the default active reviewer from</param>
        /// <returns>Id of the default active reviewer, being the first reviewer after the originator</returns>
        private DgwmWorkflowReviewLineViewModel GetDefaultActiveReviewer(DgwmWorkflowProcessViewModel viewModel)
        {
            var activeReviewer =
                viewModel.ReviewLines.FirstOrDefault(
                    m => m.ReviewerType != DgwmReviewerType.Originator && m.ReviewerID != null);
            return activeReviewer;
        }

        /// <summary>
        /// Method for building and returning the <see cref="SequenceContextModel"/> object within the workflow process view model.
        /// </summary>
        /// <param name="model">The model that the context is being built for.</param>
        /// <returns>A built <see cref="SequenceContextModel"/>.</returns>
        private SequenceContextModel BuildSequenceContext(DgwmWorkflowProcessViewModel model)
        {
            var returnResult = new SequenceContextModel();

            if (model.ReviewLines.Any(line => line.ReviewLineState == DgwmWorkflowReviewLineState.Rejected))
            {
                returnResult.PreviouslyRejected = model.SequenceState == ReviewSequenceState.RejectedToPoint;
                returnResult.RejectionInSequence = true;
                var currentReviewLine = model.ReviewLines
                    .Single(line => line.ReviewLineID == model.ReviewingLineId);

                if (currentReviewLine.ReviewLineState == DgwmWorkflowReviewLineState.PendingAction
                    || currentReviewLine.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing)
                {
                    var firstRejector = model
                        .ReviewLines
                        .First(line => line.ReviewLineState == DgwmWorkflowReviewLineState.Rejected);

                    var reviewersToStartProcess = model
                        .ReviewLines
                        .Where(line => line.ReviewLineState != DgwmWorkflowReviewLineState.NotRequired
                        && line.ReviewLineState != DgwmWorkflowReviewLineState.Rejected
                        && line != currentReviewLine
                        && line.Order <= firstRejector.Order
                        && line.ReviewerID.HasValue)
                        .OrderBy(line => line.Order)
                        .ToList();

                    returnResult.Reviewers = new SelectList(reviewersToStartProcess.AsEnumerable(), "ReviewLineID", "ReviewerDisplayName");
                }

                if (model.ReviewLines.SingleOrDefault(line => line.Order == (currentReviewLine.Order + 1)).ReviewLineState == DgwmWorkflowReviewLineState.Rejected)
                {
                    returnResult.NextReviewerRejector = true;
                }
            }

            return returnResult;
        }

        /// <summary>
        /// return a select list of the possible reviewers for a workflow
        /// </summary>
        /// <returns>Select list of the reviewers possible for a workflow</returns>
        private SelectList GetPossibleReviewers()
        {
            var reviewerUsers = GetRepository<User>().Get()
                .Where(m => m.IsNatoSupportStaff())
                .Select(
                    u => new
                    {
                        FullName = $"{u.FirstName} {u.LastName}, {u.Nationality.Abbreviation}",
                        u.Id
                    });

            return new SelectList(reviewerUsers.OrderBy(u => u.FullName), "Id", "Fullname");
        }

        #region Validation Logic

        /// <summary>
        /// Returns a boolean value as to whether the current user is the reviewer of a workflow process.
        /// <remarks>The conditions are, for each workflow state:
        /// Starting: False
        /// Closed: False
        /// Confirming Lines: User has to be the originator
        /// Under Review: User has to be the current reviewer
        /// iHubPublishing: User has to be within iHub Publishing
        /// </remarks>
        /// </summary>
        /// <param name="process">Workflow process to determine whether the current user is the reviewer for </param>
        /// <returns>Boolean value as to whether the current user is the reviewer of a workflow process</returns>
        private bool CurrentUserIsReviewerOfWorkflowProcess(DgwmWorkflowProcess process)
        {
            var workflow = process.Workflow;
            var isCurrentReviewer = false;
            switch (workflow.State)
            {
                case DgwmWorkflowState.ConfirmingLines:
                    isCurrentReviewer = ValidateCurrentUserIsOriginator(process);
                    break;

                case DgwmWorkflowState.iHubPublishing:
                    isCurrentReviewer = UserIsIniHub();
                    break;

                case DgwmWorkflowState.UnderReview:
                    isCurrentReviewer = ValidateReviewLineReviewerIsCurrentUser(process.GetCurrentViewLine());
                    break;
                case DgwmWorkflowState.Starting:
                    break;
                case DgwmWorkflowState.Closed:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(workflow.State),
                        $"Unexpected workflow state: '{workflow.State}'.");
            }

            return isCurrentReviewer;
        }

        /// <summary>
        /// Validate that the current user is the reviewer of a provided review line
        /// </summary>
        /// <param name="reviewLine">Review line to determine whether the current user is a reviewer of</param>
        /// <returns>Boolean value as to whether the current user is the reviewer of a review line</returns>
        private bool ValidateReviewLineReviewerIsCurrentUser(DgwmWorkflowReviewLine reviewLine)
        {
            var isCurrentReviewer = false;
            if (reviewLine != null)
            {
                isCurrentReviewer = reviewLine.Reviewer.Id == GetCurrentUser().Id;
            }

            return isCurrentReviewer;
        }

        /// <summary>
        /// Returns a boolean value as to whether the Originator reviewer is the current user
        /// </summary>
        /// <param name="workflowProcess">Worfklow to determine whether the current user is the originator for</param>
        /// <returns>Boolean value to</returns>
        private bool ValidateCurrentUserIsOriginator(DgwmWorkflowProcess workflowProcess)
        {
            var originator = workflowProcess.GetReviewLineOfReviewType(DgwmReviewerType.Originator);
            return ValidateReviewLineReviewerIsCurrentUser(originator);
        }

        /// <summary>
        /// Return a boolean value as to whether a workflow is in a specific state
        /// </summary>
        /// <param name="workflowId">Document Id to process whether or not has a workflow that is in a specific state closed</param>
        /// <param name="state">State to determine whether the workflow is in</param>
        /// <returns>Boolean value as to whether the worfklow is in a specific state</returns>
        private bool WorkflowIsInState(int workflowId, DgwmWorkflowState state)
        {
            var workflow = GetRepository<DgwmWorkflow>().Get(w => w.Id == workflowId).FirstOrDefault();
            return workflow != null && workflow.State == state;
        }

        /// <summary>
        /// Checks if the document is checked out to the user
        /// </summary>
        /// <param name="document">Document to check</param>
        /// <returns>Result of query</returns>
        private bool DocumentCheckedOutToUser(Document document)
        {
            var checkedOutCmsUser = _documentRevisionService.DraftCheckedOutTo(document.GetLatestCreatedRevision());

            return checkedOutCmsUser != null && checkedOutCmsUser.Id == GetCurrentUser().Id;
        }

        /// <summary>
        /// Checks whether document currently has work flow.
        /// </summary>
        /// <param name="document">Document to check.</param>
        /// <returns>Result of query.</returns>
        private bool HasDocumentGotWorkflow(Document document)
        {
            var workflow = GetWorkflowForDocument(document.Id);
            return workflow != null;
        }

        /// <summary>
        /// Returns a boolean value as to whether the contributer is a valid user within the Workflow Review module
        /// </summary>
        /// <param name="contributer">Contributer to determine whether is allowed within the Workflow Review model</param>
        /// <returns>Boolean value as to whether the contributer is a valid user within the Workflow Review model</returns>
        private bool ContributerIsValid(User contributer)
        {
            return GetPossibleReviewers().Any(m => m.Value == contributer.Id.ToString());
        }

        #endregion
    }
}
