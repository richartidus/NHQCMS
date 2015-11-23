using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Domain.Services.DGWM;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with the document review workflow for DGWM
    /// </summary>
    public class DocumentReviewController : CmsController
    {
        /// <summary>
        /// Mail handler for sending email throughout the document review workflow
        /// </summary>
        private IMailHandler m_MailHandler;

        /// <summary>
        /// Notification service for sending out notifications to users within the system
        /// </summary>
        private INotificationService m_notificationService;

        /// <summary>
        /// Create a new instance of the DocumentReviewWorkflow controller.
        /// </summary>
        /// <param name="logger">Service to write log messages with</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="membershipService">Membership service to use for working with APS.NET users</param>
        /// <param name="profileService">Membership service to use for wortking with ASP.Net profiles</param>
        /// <param name="mailHandler">Service to use for sending emails</param>
        /// <param name="notificationService">Service to use for creating notifications</param>
        public DocumentReviewController(ILogger logger, UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService, IMailHandler mailHandler,
            INotificationService notificationService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            m_MailHandler = mailHandler;
            m_notificationService = notificationService;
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
                if (workflowProcess.Workflow.State != DgwmWorkflowState.UnderReview && workflowProcess.Workflow.State != DgwmWorkflowState.Closed)
                {
                    returnResult = GetWorkflowAction(workflowProcess);
                }
                else
                {
                    var viewModel = ConvertToProcessViewModel(workflowProcess, false, false);
                    returnResult = View(viewModel);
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
                var workflow = GetWorkflowFromDocument(document.Id);
                if (workflow == null)
                    {
                    var newWorkflow = new DgwmWorkflowProcess(document, GetCurrentUser().CmsUser, m_notificationService);
                        GetRepository<DgwmWorkflow>().Save(newWorkflow.Workflow);
                        newWorkflow.ChangeState(DgwmWorkflowState.ConfirmingLines);
                        GetRepository<DgwmWorkflow>().Save(newWorkflow.Workflow);

                        returnResult = RedirectToAction("ConfirmReviewLines", new {id = newWorkflow.Workflow.Id});
                    }
                    else
                    {
                    var workflowProcess = new DgwmWorkflowProcess(workflow, m_notificationService);
                    var returnAction = GetWorkflowAction(workflowProcess);
                    returnResult = returnAction;
                    }
            }
            catch (EntityNotFoundException ex)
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
                var documentIsInState = WorkflowIsInState(workflowProcess.Workflow.Id,
                    DgwmWorkflowState.ConfirmingLines);

                if (documentIsInState)
                {
                    var viewModel = ConvertToProcessViewModel(workflowProcess, true, true);
                    returnResult = View(viewModel);
                }
                else
                {
                    returnResult = GetWorkflowAction(workflowProcess);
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
                    actionResult = RedirectToAction("Manage", new { @id = workflowprocess.Workflow.Id });
                    break;
                case DgwmWorkflowState.Closed:
                    actionResult = RedirectToAction("Manage", new { @id = workflowprocess.Workflow.Id });
                    break;
            }

            return actionResult;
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
                var workflowIsInState = WorkflowIsInState(workflowProcess.Workflow.Id,
                DgwmWorkflowState.UnderReview);
                if (workflowIsInState)
                {
                    var viewModel = ConvertToProcessViewModel(workflowProcess, true, false);
                    if (viewModel.EditableReviewLines.Count == 0)
                    {
                        ViewData["ErrorTitle"] = "Permission Error";
                        ViewData["ErrorMessage"] = "You are not the reviewer of this workflow.";
                        returnResult = View("ErrorAlert");
                    }
                    else
                    {
                        ModelState.Clear();
                        returnResult = View(viewModel);
                    }
                }
                else
                {
                    returnResult = GetWorkflowAction(workflowProcess);
                }

            }
            catch (EntityNotFoundException ex)
            {
                Logger.Log(ex.Message, LogEntry.LogType.Error);
                ViewData["ErrorTitle"] = "Workflow not found";
                ViewData["ErrorMessage"] = "The requested workflow";
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Post action for the editing of review lines. User will be 
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult EditReviewLines(DgwmWorkflowProcessViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var workflowProcess = ConvertToDGWMWorkflowProcess(viewModel);
            try
            {
                GetRepository<DgwmWorkflow>().Save(workflowProcess.Workflow);
                returnResult = RedirectToAction("Manage", new { @id = viewModel.WorkFlowId });
            }
            catch (EntityException ex)
            {
                Logger.Log(ex.Message, LogEntry.LogType.Error);
                viewModel = ConvertToProcessViewModel(workflowProcess, true, false);
                returnResult = View("EditReviewLines", viewModel);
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
            var workflowProcess = ConvertToDGWMWorkflowProcess(viewModel);
            var repo = GetRepository<DgwmWorkflow>();
            var transaction = repo.BeginTransaction();
            var defaultActiveReviewerId = GetDefaultActiveReviewer(viewModel);

            if (!defaultActiveReviewerId.HasValue)
            {
                //Validation to guarantee at least two users are selected
                viewModel = ConvertToProcessViewModel(workflowProcess, true, true);
                ModelState.AddModelError("No Reviewers", "Please select an additional reviewer to allow review process.");
                returnResult = View("ConfirmReviewLines", viewModel);
            }
            else
            {
                try
                {
                    workflowProcess.ChangeState(DgwmWorkflowState.UnderReview);
                    workflowProcess.AssignActiveReviewer(defaultActiveReviewerId.Value); ///Assigns next active reviewer
                    repo.Save(workflowProcess.Workflow);
                    transaction.Commit();
                    NotifyReviewerAndOriginator(workflowProcess.Workflow);
                    returnResult = RedirectToAction("Manage", new { @id = viewModel.WorkFlowId });
                }
                catch (EntityException ex)
                {
                    transaction.Rollback();
                    Logger.Log(ex.Message, LogEntry.LogType.Error);
                    viewModel = ConvertToProcessViewModel(workflowProcess, true, true);
                    returnResult = View("ConfirmReviewLines", viewModel);
                }
            }

            return returnResult;
        }


        /// <summary>
        /// Notify appropriate users of the system that activity has occurred
        /// </summary>
        private void NotifyReviewerAndOriginator(DgwmWorkflow workflow)
        {
            // Get the originator of the document
            // Get the current reviewer of the document
            // Send email to the originator stating that the workflow has new activity
            // Send an email to the current reviewer that they are now reviewing the document
            var originatorUserID = workflow.GetOriginatorUser();
            var originatorUser = GetRepository<User>().Get(originatorUserID.Value);
            SendEmailAndNotification("New activity on document workflow", originatorUser, workflow);

            var currentReviewerID = workflow.GetCurrentReviewer();
            var currentReviewer = GetRepository<User>().Get(currentReviewerID.Value);
            SendEmailAndNotification("A document is ready for your approval", currentReviewer,workflow);
        }


        /// <summary>
        /// Email a user with a message
        /// </summary>
        /// <param name="message">Body of the email and notification</param>
        private void SendEmailAndNotification(string message, User user, DgwmWorkflow workflow)
        {
            m_notificationService.SendNotification(
                user,
                workflow.GetGroup(),
                Notification.Categories.Action,
                message,
                "DocumentReview",
                "Manage",
                workflow.Id
                );
        }

        /// <summary>
        /// Provides a vote on a specific review line
        /// </summary>
        /// <param name="viewModel">The view model returned from the view</param>
        /// <param name="vote">A string representation of the vote casted</param>
        /// <returns>The Manage view with an updated list of review lines</returns>
        [ValidateAntiForgeryToken]
        public void Vote(DgwmWorkflowProcessViewModel viewModel)
        {
            var DGWMWorkFlow = GetRepository<DgwmWorkflow>().Get().FirstOrDefault(d => d.Id == viewModel.WorkFlowId);

            if (DGWMWorkFlow.State == DgwmWorkflowState.UnderReview)
            {
                var domainModel = ConvertToDGWMWorkflowProcess(viewModel);
                var currentLine = domainModel.GetCurrentViewLine();

                if (!string.IsNullOrEmpty(viewModel.Comment))
                {
                    viewModel.Comment = viewModel.Comment + " [" + viewModel.Decision + "]";
                    var comment = new DgwmWorkflowComment(viewModel.Comment, GetCurrentUser().CmsUser);
                    currentLine.Comments.Add(comment);
                }

                if (currentLine != null)
                {
                    var currentUser = GetCurrentUser().CmsUser;
                    if (currentLine.ReviewerId == currentUser.Id)
                    {
                        switch (viewModel.Decision)
                        {
                            case "Approved":
                                domainModel.ProgressWorkflow();
                                GetRepository<DgwmWorkflow>().Save(domainModel.Workflow);
                                if (domainModel.Workflow.State != DgwmWorkflowState.Closed)
                                {
                                    NotifyReviewerAndOriginator(domainModel.Workflow);
                                }
                                else
                                {
                                    var originatorUserId = domainModel.Workflow.GetOriginatorUser();
                                    var originatoruser = GetRepository<User>().Get(originatorUserId.Value);
                                    SendEmailAndNotification("The review workflow has finished and is now closed", 
                                        originatoruser,domainModel.Workflow);

                                }
                                break;

                            case "Rejected":
                                if (viewModel.SelectReviewerId.HasValue)
                                {
                                    domainModel.RegressWorkflow(viewModel.SelectReviewerId.Value);
                                    GetRepository<DgwmWorkflow>().Save(domainModel.Workflow);
                                    NotifyReviewerAndOriginator(domainModel.Workflow);
                                }
                                break;
                        }
                    }
                    else
                    {
                        throw new AccessViolationException("User is not the current reviewer.");
                    }
                }
            }
        }

        /// <summary>
        /// Return a WorkflowProcess object from a workflow Id
        /// </summary>
        /// <param name="workflowId">Id of the workflow to construct a workflow process from</param>
        /// <returns>Workflow process, derived from the workflow id provided</returns>
        private DgwmWorkflowProcess GetWorkflowProcess(int workflowId)
        {
            var workflow = GetRepository<DgwmWorkflow>().Get(workflowId);
            var workflowProcess = new DgwmWorkflowProcess(workflow, m_notificationService);
            return workflowProcess;
        }


        /// <summary>
        /// Convert a workflow process to a view model, using the converter classes
        /// </summary>
        /// <param name="process">Process to convert to a view model</param>
        /// <param name="editView">Boolean value as to whether the model should prompt the view to be editable</param>
        /// <param name="editAllReviewers">Boolean value as to whether the model should allow the editing of all users</param>
        /// <returns>View model, derived from the workflow process provided</returns>
        private DgwmWorkflowProcessViewModel ConvertToProcessViewModel(DgwmWorkflowProcess process, bool editView, bool editAllReviewers)
        {
            var converter = new DgwmWorkflowProcessConverter(UnitOfWork);
            var userIsActiveReviewer = converter.UserIsActiveReviewer(process, GetCurrentUser().CmsUser);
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
                    reviewLines.Add(line.ReviewLineID);
                }
            }
            else
            {
                if (model.IsActiveReviewer)
                {
                    var currentReviewLine =
                        model.ReviewLines
                            .FirstOrDefault(l => l.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing);
                    if (currentReviewLine != null)
                    {
                        foreach (var line in model.ReviewLines)
                        {
                            if (line.Order > currentReviewLine.Order)
                            {
                                reviewLines.Add(line.ReviewLineID);
                            }
                        }
                    }
                }
            }

            foreach (var line in model.ReviewLines)
            {
                line.CurrentUser = GetCurrentUser().CmsUser;
            }

            model.CurrentUser = GetCurrentUser().CmsUser;

            return reviewLines;
        }

        /// <summary>
        /// Increase a Review Line's order within a list of Review lines in a workflow
        /// </summary>
        /// <param name="reviewLineId">The Id of the review line to increase order for</param>
        /// <param name="workflowId">The workflow that the review line is included within</param>
        /// <returns>Partial view containing the updated list of review lines</returns>
        [ValidateAjaxAntiForgeryToken]
        [HttpPost]
        public PartialViewResult IncreaseReviewLineOrder(int reviewLineId, DgwmWorkflowProcessViewModel process)
        {
            var workflowProcess = ConvertToDGWMWorkflowProcess(process);
            workflowProcess.IncreaseReviewLineOrder(reviewLineId);
            var viewModel = ConvertToProcessViewModel(workflowProcess, true, false);
            ModelState.Clear();
            return PartialView("DisplayTemplates/_EditReviewLines", viewModel);
        }

        /// <summary>
        /// Decrease a Review Line's order within a list of Review Lines in a workflow
        /// </summary>
        /// <param name="reviewLineId">The id of the review line to increase order for</param>
        /// <param name="workflowId">The workflow that the review line is included within</param>
        /// <returns>Partial view containing the updated list of review lines</returns>
        [ValidateAjaxAntiForgeryToken]
        [HttpPost]
        public PartialViewResult DecreaseReviewLineOrder(int reviewLineId, DgwmWorkflowProcessViewModel process)
        {
            var workflowProcess = ConvertToDGWMWorkflowProcess(process);
            workflowProcess.DecreaseReviewerOrder(reviewLineId);
            var viewModel = ConvertToProcessViewModel(workflowProcess, true, false);
            ModelState.Clear();
            return PartialView("DisplayTemplates/_EditReviewLines", viewModel);
        }

        /// <summary>
        /// Convert a view model to a domain model
        /// </summary>
        /// <param name="viewModel">View model to convert to a domain model</param>
        /// <returns>Domain model, derived from the view model provided</returns>
        private DgwmWorkflowProcess ConvertToDGWMWorkflowProcess(DgwmWorkflowProcessViewModel viewModel)
        {
            var converter = new DgwmWorkflowProcessConverter(UnitOfWork);
            var domainModel = converter.ToDomainModel(viewModel, m_notificationService);
            return domainModel;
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
        /// Retrieve an open workflow, if it exists, from a document id
        /// </summary>
        /// <param name="documentId">Document Id to retrieve a workflow for</param>
        /// <returns>Workflow object for the document id</returns>
        private DgwmWorkflow GetWorkflowFromDocument(int documentId)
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
        private int? GetDefaultActiveReviewer(DgwmWorkflowProcessViewModel viewModel)
        {
            var returnId = default(int?);
            var activeReviewer =
                viewModel.ReviewLines.FirstOrDefault(m => m.ReviewerType != DgwmReviewerType.Originator && m.ReviewerID != null);
            if (activeReviewer != null)
            {
                returnId = activeReviewer.ReviewLineID;
            }
            return returnId;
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
            var comment = new DgwmWorkflowComment(viewModel.Comment, GetCurrentUser().CmsUser);
            var reviewLine = GetRepository<DgwmWorkflowReviewLine>().Get(viewModel.ReviewLineId);
            reviewLine.Comments.Add(comment);
            var workFlow = GetRepository<DgwmWorkflow>().Get(w => w.ReviewerLines.Any(r => r.Id == reviewLine.Id)).FirstOrDefault();

            if (!string.IsNullOrEmpty(viewModel.Comment)
                && reviewLine.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing
                && reviewLine.Reviewer.Id == GetCurrentUser().CmsUser.Id)
            {
                GetRepository<DgwmWorkflowReviewLine>().Save(reviewLine);
            }

            return RedirectToAction("Manage", "DocumentReview", new { Id = workFlow.Id });
        }

        /// <summary>
        /// Remove a comment from the review line.
        /// </summary>
        /// <param name="id">Id of the comment to remove</param>
        /// <param name="userId">Id of the user making the request to delete the comment (users can only delete their own comments)</param>
        /// <returns>back to the manage screen that the user was on</returns>
        [ValidateAntiForgeryToken]
        public void RemoveComment(int id, int userId)
        {
            var reviewLine = GetRepository<DgwmWorkflowReviewLine>().Get(r => r.Comments.Where(c => c.Id == id).Any()).FirstOrDefault();
            if (GetCurrentUser().CmsUser.Id == userId)
            {
                var comment = reviewLine.Comments.Where(c => c.Id == id).FirstOrDefault();
                if (comment != null)
                {
                    reviewLine.Comments.Remove(comment);
                    GetRepository<DgwmWorkflowReviewLine>().Save(reviewLine);
                }
            }
        }
    }
}