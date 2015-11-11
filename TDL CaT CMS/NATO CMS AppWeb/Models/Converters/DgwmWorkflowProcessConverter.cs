using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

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
        /// Constructor for the Convert, passing in a unit of work for accessing repositories
        /// </summary>
        /// <param name="unitOfWork">Unit of work to access repositories</param>
        public DgwmWorkflowProcessConverter(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException("unitOfWork","Unit of work cannot be null");
            }
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Convert the domain model to the view model
        /// </summary>
        /// <param name="domainModel">Domain model to convert to a view model</param>
        /// <param name="isEditing">Depicts whether the view model is for editing or not</param>
        /// <param name="isActiveReviewer">Depicts whether the currently logged in user is the active reviewer </param>
        /// <returns>View model derived from the domain model</returns>
        public DgwmWorkflowProcessViewModel ToViewModel(DgwmWorkflowProcess domainModel, bool isEditing, bool isActiveReviewer)
        {
            var converter = new DgwmWorkflowReviewLineConverter(m_unitOfWork);
            var viewModel = new DgwmWorkflowProcessViewModel()
            {
                WorkFlowId = domainModel.Workflow.Id,
                ReviewLines = converter.ToViewModels(domainModel.Workflow.ReviewerLines).ToList(),
                IsEditing = isEditing,
                IsActiveReviewer = isActiveReviewer,
                State = domainModel.Workflow.State
            };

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
            workflowProcess.ChangeState(viewModel.State);
            workflowProcess.AmmendReviewerLines(reviewLines);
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
            if (currentViewLine.Reviewer != null)
            {
             isActive = currentViewLine.Reviewer.Id == user.Id;   
            }
            return isActive;
        }
    }
}