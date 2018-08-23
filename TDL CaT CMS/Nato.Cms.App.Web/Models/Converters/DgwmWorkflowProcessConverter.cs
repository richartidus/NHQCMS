using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DGWM;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Responsible for the Conversion of the DgwmWorkflowProcess domain model to
    /// a view model, and vice versa.
    /// </summary>
    public class DgwmWorkflowProcessConverter
    {
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Gets the current <see cref="User"/> viewing the workflow status.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowProcessConverter"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to access repositories</param>
        /// <param name="currentUser">Gets the current <see cref="User"/> viewing the workflow status.</param>
        public DgwmWorkflowProcessConverter(UnitOfWork unitOfWork, User currentUser)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException("unitOfWork", "Unit of work cannot be null");
            }

            if (currentUser == null)
            {
                throw new ArgumentNullException(nameof(currentUser));
            }

            m_unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        /// <summary>
        /// Convert the domain model to the view model
        /// </summary>
        /// <param name="domainModel">Domain model to convert to a view model</param>
        /// <param name="isEditing">Depicts whether the view model is for editing or not</param>
        /// <param name="isActiveReviewer">Depicts whether the currently logged in user is the active reviewer </param>
        /// <returns>View model derived from the domain model</returns>
        public DgwmWorkflowProcessViewModel ToViewModel(
            DgwmWorkflowProcess domainModel,
            bool isEditing,
            bool isActiveReviewer)
        {
            var converter = new DgwmWorkflowReviewLineConverter(m_unitOfWork);

            var currentViewLine = domainModel.GetCurrentViewLine();
            var viewModel = new DgwmWorkflowProcessViewModel()
            {
                DocumentId = domainModel.Workflow.Document.Id,
                WorkFlowId = domainModel.Workflow.Id,
                ReviewLines = converter.ToViewModels(domainModel.Workflow.ReviewerLines, isActiveReviewer).ToList(),
                IsEditing = isEditing,
                IsActiveReviewer = isActiveReviewer,
                IsPreviousReviewer = CheckIfPreviousReviewer(domainModel),
                ReviewingLineId = currentViewLine?.Id,
                State = domainModel.Workflow.State,
                SequenceState = domainModel.Workflow.SequenceState
            };
            viewModel.ReturnReviewers = GetReturnReviewersSelectList(viewModel.ReviewLines, currentViewLine);

            // Assign current review line
            foreach (var reviewLine in viewModel.ReviewLines)
            {
                if (currentViewLine != null && reviewLine.ReviewLineID == currentViewLine.Id)
                {
                    reviewLine.IsCurrentReviewLine = true;
                }
            }

            // If this is an AC/322 document, set property to see if it has a draft header logo.
            // AC/322 documents with a draft header logo cannot be published.
            var ac322Document = domainModel.Workflow.Document as Ac322Document;
            if (ac322Document?.HeaderLogo != null)
            {
                viewModel.Ac322HeaderLogoDraft = ac322Document.HeaderLogo.DraftHeader;
            }

            return viewModel;
        }

        /// <summary>
        /// Convert the view model to the domain model
        /// </summary>
        /// <param name="viewModel">View model to convert to a domain model</param>
        /// <returns>Domain model, derived from the view model provided</returns>
        public DgwmWorkflowProcess ToDomainModel(DgwmWorkflowProcessViewModel viewModel)
        {
            var converter = new DgwmWorkflowReviewLineConverter(m_unitOfWork);
            var reviewLines = converter.ToDomainModels(viewModel.ReviewLines);
            var workflow = m_unitOfWork.GetRepository<DgwmWorkflow>().Get(viewModel.WorkFlowId);
            var workflowProcess = new DgwmWorkflowProcess(workflow);
            workflowProcess.AmmendReviewerLines(reviewLines);
            if (workflowProcess.Workflow.PreviousReview == null
                && workflowProcess.GetCurrentViewLine() != null)
            {
                workflowProcess.Workflow.PreviousReview = new DgwmWorkflowPreviousReviewAction(
                workflowProcess
                .GetCurrentViewLine());
            }
            else if (workflowProcess.Workflow.PreviousReview != null
                && workflowProcess.GetCurrentViewLine() != null)
            {
                workflowProcess.Workflow.PreviousReview.SetPreviousReviewAction(
                    workflowProcess
                    .GetCurrentViewLine());
            }

            workflowProcess.ActionType = viewModel.ActionType;
            if (viewModel.SelectedReviewLineId.HasValue)
            {
                workflowProcess.SelectedReviewer = viewModel.SelectedReviewLineId.Value;
            }

            return workflowProcess;
        }

        /// <summary>
        /// Returns a boolean value as to whether the user is the active reviewer of the document
        /// </summary>
        /// <param name="process">Process to check whether the user is the active reviewer of the document</param>
        /// <param name="user">User to determine whether is the active reviewer of the document</param>
        /// <returns>Boolean value as to whether the user is the active reviewer of the document</returns>
        public bool UserIsActiveReviewer(DgwmWorkflowProcess process, User user)
        {
            var isActive = false;
            var currentViewLine = process.GetCurrentViewLine();
            if (currentViewLine != null)
            {
                isActive = currentViewLine.Reviewer?.Id == user.Id;
                if (process.Workflow.State == DgwmWorkflowState.iHubPublishing && isActive == false)
                {
                    var iHubUsers = m_unitOfWork.GetRepository<CmsGlobalRole>()
                        .Get(m => m.Role == GlobalRole.iHubPublishing)
                        .Select(m => m_unitOfWork.GetRepository<User>().Get(m.UserId.Value));
                    isActive = iHubUsers.Any(m => m.Id == user.Id);
                }
            }

            return isActive;
        }

        /// <summary>
        /// Checks if the <see cref="User"/> viewing the workflow was the previous reviewer.
        /// </summary>
        /// <param name="process">Workflow being viewed.</param>
        /// <returns>True if user was last reviewer, false otherwise.</returns>
        private bool CheckIfPreviousReviewer(DgwmWorkflowProcess process)
        {
            var isPreviousReviewer = false;
            var previousReviewLine = process.GetCurrentViewLine()?.GetPreviousExcludingNotRequired();

            if (previousReviewLine != null && previousReviewLine.Reviewer.Id == _currentUser.Id)
            {
                isPreviousReviewer = true;
            }

            return isPreviousReviewer;
        }

        /// <summary>
        /// Return a select list of previous reviewers for a reviewer that rejects the document
        /// </summary>
        /// <param name="reviewLines">The review lines that within the workflow</param>
        /// <param name="currentViewLine">The current view line within the workflow</param>
        /// <returns>Select list of previous reviewers for a reviewer that rejects the document</returns>
        private SelectList GetReturnReviewersSelectList(
            IEnumerable<DgwmWorkflowReviewLineViewModel> reviewLines,
            DgwmWorkflowReviewLine currentViewLine)
        {
            var returnReviewers = reviewLines
                .Where(rl => currentViewLine != null && rl.ReviewerID != null && rl.Order < currentViewLine.Order)
                .OrderBy(r => r.Order)
                .Select(
                    rl => new
                    {
                        FullName =
                            string.Format(
                                "{0}, {1}",
                                rl.ReviewerName,
                                EnumHelper.GetValueDisplayName<DgwmReviewerType>(rl.ReviewerType)),
                        Id = rl.ReviewLineID
                    });
            var selectlist = new SelectList(returnReviewers, "Id", "FullName");

            if (selectlist.Any())
            {
                selectlist.First().Selected = true;
            }

            return selectlist;
        }
    }
}
