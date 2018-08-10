using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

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
        private UnitOfWork m_unitOfWork;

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

            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Convert the domain model to a view model
        /// </summary>
        /// <param name="domainModel">Domain model, to be converted to a view model</param>
        /// <returns>Domain model, derived from a view model</returns>
        public DgwmWorkflowReviewLineViewModel ToViewModel(DgwmWorkflowReviewLine domainModel, bool isActiveReviewer)
        {
            var reviewerUsers = m_unitOfWork.GetRepository<User>().Get()
                .Where(m => m.IsNatoSupportStaff())
                .Select(
                    u => new
                    {
                        FullName = string.Format("{0} {1}, {2}", u.FirstName, u.LastName, u.Nationality.Abbreviation),
                        Id = u.Id
                    });

            var directorUser = m_unitOfWork.GetRepository<CmsGlobalRole>()
                .Get(m => m.Role == GlobalRole.Director)
                .Select(
                    r => new
                    {
                        FullName =
                            string.Format(
                                "{0} {1}, {2}",
                                r.User.FirstName,
                                r.User.LastName,
                                r.User.Nationality.Abbreviation),
                        Id = r.UserId
                    });

            var deputyDirectorUser = m_unitOfWork.GetRepository<CmsGlobalRole>()
                .Get(m => m.Role == GlobalRole.DeputyDirector)
                .Select(
                    r => new
                    {
                        FullName =
                            string.Format(
                                "{0} {1}, {2}",
                                r.User.FirstName,
                                r.User.LastName,
                                r.User.Nationality.Abbreviation),
                        Id = r.UserId
                    });

            var nationalViceChairmanUser = m_unitOfWork.GetRepository<CmsGlobalRole>()
                .Get(m => m.Role == GlobalRole.NationalCoViceChairman)
                .Select(
                    r => new
                    {
                        FullName =
                            string.Format(
                                "{0} {1}, {2}",
                                r.User.FirstName,
                                r.User.LastName,
                                r.User.Nationality.Abbreviation),
                        Id = r.UserId
                    });

            var viewModel = new DgwmWorkflowReviewLineViewModel()
            {
                ReviewLineID = domainModel.Id,
                ReviewLineState = GetReviewLineStateForViewModel(domainModel),
                Order = domainModel.Order,
                ReviewerType = domainModel.ReviewerType,
                ReviewerName =
                    domainModel.Reviewer == null ? string.Empty : UserHelper.GetFullUserName(domainModel.Reviewer),
                ReviewerID = domainModel.Reviewer?.Id,
                Reviewers = new SelectList(reviewerUsers.OrderBy(u => u.FullName), "Id", "Fullname"),
                Director = new SelectList(directorUser, "Id", "Fullname"),
                DeputyDirector = new SelectList(deputyDirectorUser, "Id", "Fullname"),
                NationalCoViceChairman = new SelectList(nationalViceChairmanUser, "Id", "Fullname"),
                AllowIncreaseOrder = true,
                AllowDecreaseOrder = true,
                Comments = domainModel.Comments == null ? new List<DgwmWorkflowComment>() : domainModel.Comments,
                CanEditComments = isActiveReviewer
            };

            if (viewModel.ReviewerType == DgwmReviewerType.IHubPublishing)
            {
                var iHubPublishingReviewers =
                    m_unitOfWork.GetRepository<CmsGlobalRole>()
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
                domainModels.Add(ToDomainModel(line));
            }

            return domainModels.OrderBy(m => m.Order);
        }

        /// <summary>
        /// Convert a view model to a domain model
        /// </summary>
        /// <param name="model">View model to convert to a domain model</param>
        /// <returns>A domain model, derived from the view model provided</returns>
        public DgwmWorkflowReviewLine ToDomainModel(DgwmWorkflowReviewLineViewModel model)
        {
            var reviewLine = default(DgwmWorkflowReviewLine);
            if (!ReviewLineIsNew(model)
                && model.ReviewerID.HasValue)
            {
                reviewLine = m_unitOfWork.GetRepository<DgwmWorkflowReviewLine>().Get(model.ReviewLineID);
            }
            else
            {
                reviewLine = new DgwmWorkflowReviewLine(model.ReviewerType);
            }

            if (model.ReviewerID.HasValue)
            {
                var reviewer = m_unitOfWork.GetRepository<User>().Get(model.ReviewerID.Value);
                reviewLine.Reviewer = reviewer;
            }

            reviewLine.Order = model.Order;
            reviewLine.ReviewerType = model.ReviewerType;
            reviewLine.ReviewLineState = model.ReviewLineState;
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
    }
}
