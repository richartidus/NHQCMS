using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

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
        /// Constructer for the Converter, passing in a unit of work for accessing repositories
        /// </summary>
        /// <param name="unitOfWork">Unit of work to access repositories</param>
        public DgwmWorkflowReviewLineConverter(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException("unitOfWork","Unit of work cannot be null");
            }
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Convert the domain model to a view model
        /// </summary>
        /// <param name="domainModel">Domain model, to be converted to a view model</param>
        /// <returns>Domain model, derived from a view model</returns>
        public DgwmWorkflowReviewLineViewModel ToViewModel(DgwmWorkflowReviewLine domainModel)
        {
            var users = m_unitOfWork.GetRepository<User>().Get()
                   .Where(m => m.IsNatoHqStaff())
                  .Select(u => new
            {
                FullName = string.Format("{0} {1}, {2}", u.FirstName, u.LastName, u.Nationality.Abbreviation),
                Id = u.Id
            });
            var viewModel = new DgwmWorkflowReviewLineViewModel()
            {
                ReviewLineID = domainModel.Id,
                ReviewLineState = domainModel.ReviewLineState,
                Order = domainModel.Order,
                ReviewerType = domainModel.ReviewerType,
                ReviewerName = domainModel.Reviewer == null ? "" : UserHelper.GetFullUserName(domainModel.Reviewer),
                ReviewerID = (domainModel.ReviewerId != null) ? domainModel.ReviewerId : null,
                Reviewers =  new SelectList(users.OrderBy(u => u.FullName), "Id", "Fullname"),
                AllowIncreaseOrder = true,
                AllowDecreaseOrder = true
            };
            return viewModel;
        }

        /// <summary>
        /// Retrieves the current IHub users
        /// </summary>
        /// <param name="viewModel">The review line view model</param>
        /// <returns>The current Ihub users within the system</returns>
        private List<User> GetIHubUsers(DgwmWorkflowReviewLineViewModel viewModel)
        {
            var users = new List<User>();
            if (viewModel.ReviewerType == DgwmReviewerType.IHubPublishing)
            {
                 users = m_unitOfWork.GetRepository<CmsGlobalRole>().Get()
                    .Where(m => m.Role == GlobalRole.iHubPublishing)
                    .Select(f => m_unitOfWork.GetRepository<User>().Get(f.UserId.Value)).ToList();

            }
            return users;
        }

        /// <summary>
        /// Convert a list of domain models to a view model
        /// </summary>
        /// <param name="domainModels">Domain models, to be converted to view models</param>
        /// <returns>A list of view models, derived from a list of domain models</returns>
        public IEnumerable<DgwmWorkflowReviewLineViewModel> ToViewModels(IEnumerable<DgwmWorkflowReviewLine> domainModels)
        {
            return domainModels.Select(ToViewModel).OrderBy(l => l.Order).ToList();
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
            var existingLine = m_unitOfWork.GetRepository<DgwmWorkflowReviewLine>().Get(model.ReviewLineID);
            existingLine.ReviewerId = model.ReviewerID;
            existingLine.Order = model.Order;
            existingLine.ReviewerType = model.ReviewerType;
            existingLine.ReviewLineState = model.ReviewLineState;
            return existingLine;
        }
    }
}