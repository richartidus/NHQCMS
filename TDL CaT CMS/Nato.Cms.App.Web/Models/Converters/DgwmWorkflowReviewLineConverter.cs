using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// A convertor responsible for the conversion of a DgwmWorkFlowReviewLine to a View Model and back
    /// To a domain model
    /// </summary>
    public class DgwmWorkflowReviewLineConverter
    {
        /// <summary>
        /// Private member variable for the unit of work, responsible for database interaction
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowReviewLineConverter"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to access repositories</param>
        public DgwmWorkflowReviewLineConverter(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException("unitOfWork", "Unit of work cannot be null");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Convert the domain model to a view model
        /// </summary>
        /// <param name="domainModel">Domain model, to be converted to a view model</param>
        /// <returns>Domain model, derived from a view model</returns>
        public DgwmWorkflowReviewLineViewModel ToViewModel(DgwmWorkflowReviewLine domainModel, bool isActiveReviewer)
        {
            var reviewerUsers = _unitOfWork.GetRepository<User>().Get()
                .Where(m => m.IsNatoSupportStaff())
                .Select(
                    u => new
                    {
                        u.DisplayName,
                        u.Id
                    });

            var viewModel = new DgwmWorkflowReviewLineViewModel()
            {
                ReviewLineID = domainModel.Id,
                ReviewLineState = GetReviewLineStateForViewModel(domainModel),
                Order = domainModel.Order,
                ReviewerType = domainModel.ReviewerType,
                ReviewerName =
                    domainModel.Reviewer == null ? string.Empty : domainModel.Reviewer.DisplayName,
                ReviewerID = domainModel.Reviewer?.Id,
                Reviewers = new SelectList(reviewerUsers.OrderBy(u => u.DisplayName), "Id", "DisplayName"),
                Director = GetGlobalRoleUserSelectList(GlobalRole.Director),
                DeputyDirector = GetGlobalRoleUserSelectList(GlobalRole.DeputyDirector),
                NationalCoViceChairman = GetGlobalRoleUserSelectList(GlobalRole.NationalCoViceChairman),
                Dgims = GetGlobalRoleUserSelectList(GlobalRole.Dgims),
                AllowIncreaseOrder = true,
                AllowDecreaseOrder = true,
                Comments = domainModel.Comments == null ? new List<DgwmWorkflowComment>() : domainModel.Comments,
                CanEditComments = isActiveReviewer,
                ActionOfficers = GetActionOfficersSelectList(domainModel.Workflow.Document.ActionOfficers.ToList())
            };

            if (viewModel.ReviewerType == DgwmReviewerType.IHubPublishing)
            {
                var iHubPublishingReviewers =
                    _unitOfWork.GetRepository<Nhqc3sGlobalRole>()
                        .Get(roles => roles.Role == GlobalRole.iHubPublishing)
                        .Select(r => r.User);
                viewModel.iHubPublishingReviewerNames = new List<string>();

                foreach (var user in iHubPublishingReviewers)
                {
                    viewModel.iHubPublishingReviewerNames.Add(user.ToString());
                }
            }

            return viewModel;
        }

        /// <summary>
        /// Convert a list of domain models to a view model
        /// </summary>
        /// <param name="domainModels">Domain models, to be converted to view models</param>
        /// <returns>A list of view models, derived from a list of domain models</returns>
        public IEnumerable<DgwmWorkflowReviewLineViewModel> ToViewModels(
            IEnumerable<DgwmWorkflowReviewLine> domainModels,
            bool isActiveReviewer)
        {
            return domainModels.Select(m => ToViewModel(m, isActiveReviewer)).OrderBy(l => l.Order).ToList();
        }

        /// <summary>
        /// Convert a list of view models to a list of domain models
        /// </summary>
        /// <param name="models">View models to convert to domain models</param>
        /// <returns>A list of domain models, derived from the view models provided</returns>
        public IEnumerable<DgwmWorkflowReviewLine> ToDomainModels(IEnumerable<DgwmWorkflowReviewLineViewModel> models)
        {
            var domainModels = new List<DgwmWorkflowReviewLine>();
            foreach (var line in models)
            {
                var reviewLine = default(DgwmWorkflowReviewLine);
                if (line.ReviewLineID != 0)
                {
                    reviewLine = GetReviewLine(line);
                }
                else
                {
                    reviewLine = ConstructReviewLine(line);
                }

                domainModels.Add(reviewLine);
            }

            return domainModels.OrderBy(m => m.Order);
        }

        /// <summary>
        /// Method for retrieving a review line from the database.
        /// </summary>
        /// <param name="model">The model to get review line details from.</param>
        /// <returns>A review line.</returns>
        public DgwmWorkflowReviewLine GetReviewLine(DgwmWorkflowReviewLineViewModel model)
        {
            var reviewLine = _unitOfWork.GetRepository<DgwmWorkflowReviewLine>().Get(model.ReviewLineID);
            var reviewer = reviewLine.Reviewer;
            if (model.ReviewerID.HasValue &&
                model.ReviewerType != DgwmReviewerType.IHubPublishing)
            {
                reviewLine.Reviewer = _unitOfWork.GetRepository<User>().Get(model.ReviewerID.Value);
                if (model.ReviewLineState != DgwmWorkflowReviewLineState.Approved &&
                    model.ReviewLineState != DgwmWorkflowReviewLineState.Reviewing)
                {
                    reviewLine.ReviewLineState = DgwmWorkflowReviewLineState.PendingAction;
                }
            }
            else if (model.ReviewerID.HasValue == false &&
                model.ReviewerType != DgwmReviewerType.IHubPublishing)
            {
                // No reviewer has been selected, making this an optional line.
                // Remove the reviewer from the domain model of the line.
                reviewLine.Reviewer = null;
                reviewLine.ReviewLineState = DgwmWorkflowReviewLineState.NotRequired;
            }

            reviewLine.Order = model.Order;
            return reviewLine;
        }

        /// <summary>
        /// Method for constructing a review line.
        /// </summary>
        /// <param name="model">The model to build the review line with.</param>
        /// <returns>A built review line.</returns>
        public DgwmWorkflowReviewLine ConstructReviewLine(DgwmWorkflowReviewLineViewModel model)
        {
            var reviewLine = new DgwmWorkflowReviewLine(model.ReviewerType);

            reviewLine.Order = model.Order;
            reviewLine.ReviewerType = model.ReviewerType;
            reviewLine.ReviewLineState = model.ReviewLineState;

            if (model.ReviewerID.HasValue &&
                model.ReviewerType != DgwmReviewerType.IHubPublishing)
            {
                reviewLine.Reviewer = _unitOfWork.GetRepository<User>().Get(model.ReviewerID.Value);
                if (model.ReviewLineState != DgwmWorkflowReviewLineState.Approved &&
                    model.ReviewLineState != DgwmWorkflowReviewLineState.Reviewing)
                {
                    reviewLine.ReviewLineState = DgwmWorkflowReviewLineState.PendingAction;
                }
            }
            else if (model.ReviewerType == DgwmReviewerType.IHubPublishing)
            {
                reviewLine.ReviewLineState = DgwmWorkflowReviewLineState.PendingAction;
            }
            else
            {
                // No reviewer has been selected, making this an optional line.
                // Remove the reviewer from the domain model of the line.
                var temp = reviewLine.Reviewer;
                reviewLine.Reviewer = null;
                reviewLine.ReviewLineState = DgwmWorkflowReviewLineState.NotRequired;
            }

            return reviewLine;
        }

        /// <summary>
        /// Return a boolean value as to whether the review line is a new addition to the workflow
        /// </summary>
        /// <param name="viewModel">Review line to determine whether is new</param>
        /// <returns>Boolean value as to whether the review line is a new addition to the workflow</returns>
        private bool ReviewLineIsNew(DgwmWorkflowReviewLineViewModel viewModel)
        {
            return viewModel.ReviewLineID == 0;
        }

        /// <summary>
        /// Return the relevant Review Line State, derived from a Review line domain model. If the line does not have a
        /// Reviewer, and the review line is not iHubPublishing, the review line state is set to Not Required.
        /// </summary>
        /// <param name="reviewLine">Review line to retrieve a review line state for</param>
        /// <returns>Review line state for the review line domain model</returns>
        private DgwmWorkflowReviewLineState GetReviewLineStateForViewModel(DgwmWorkflowReviewLine reviewLine)
        {
            var reviewLineState = reviewLine.ReviewLineState;
            if (reviewLine.Reviewer == null && reviewLine.ReviewerType != DgwmReviewerType.IHubPublishing)
            {
                reviewLineState = DgwmWorkflowReviewLineState.NotRequired;
            }

            return reviewLineState;
        }

        /// <summary>
        /// Retrieve a <see cref="SelectList"/> populated with the corresponding <see cref="Nhqc3sGlobalRole"/>.
        /// </summary>
        /// <param name="actionOfficers">The action officers to build the select list with.</param>
        /// <returns>A <see cref="SelectList"/> populated with the action officers.</returns>
        private SelectList GetActionOfficersSelectList(List<User> actionOfficers)
        {
            var user = actionOfficers
                .Select(
                    actionOfficer => new
                    {
                        FullName = actionOfficer.DisplayName,
                        actionOfficer.Id
                    });

            return new SelectList(user, "Id", "Fullname");
        }

        /// <summary>
        /// Retrieve a <see cref="SelectList"/> populated with the corresponding <see cref="Nhqc3sGlobalRole"/>.
        /// </summary>
        /// <param name="globalRole">The <see cref="GlobalRole"/> type to retrieve.</param>
        /// <returns>A <see cref="SelectList"/> populated with the corresponding <see cref="Nhqc3sGlobalRole"/>.</returns>
        private SelectList GetGlobalRoleUserSelectList(GlobalRole globalRole)
        {
            var user = _unitOfWork.GetRepository<Nhqc3sGlobalRole>()
                .Get(m => m.Role == globalRole)
                .Select(
                    role => new
                    {
                        FullName = role.User.DisplayName,
                        Id = role.UserId
                    });

            return new SelectList(user, "Id", "Fullname");
        }
    }
}
