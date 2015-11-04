using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// A convertor responsible for the conversion of a DgwmWorkFlowReviewLine to a View Model and back
    /// To a domain model
    /// </summary>
    public class DgwmWorkflowReviewLineConverter
    {
        /// <summary>
        /// Convert the domain model to a view model
        /// </summary>
        /// <param name="domainModel">Domain model, to be converted to a view model</param>
        /// <returns>Domain model, derived from a view model</returns>
        public DgwmWorkflowReviewLineViewModel ToViewModel(DgwmWorkflowReviewLine domainModel)
        {
            var viewModel = new DgwmWorkflowReviewLineViewModel()
            {
                ReviewLineID = domainModel.Id,
                State = domainModel.State,
                Order = domainModel.Order,
                ReviewerType = domainModel.ReviewerType,
                ReviewerName = "John Doe",
                ReviewerID = (domainModel.Reviewer != null) ? domainModel.Reviewer.Id : 0,
                EditReviewers = false
            };
            return viewModel;
        }

        /// <summary>
        /// Convert a list of domain models to a view model
        /// </summary>
        /// <param name="domainModels">Domain models, to be converted to view models</param>
        /// <returns>A list of view models, derived from a list of domain models</returns>
        public IEnumerable<DgwmWorkflowReviewLineViewModel> ToViewModels(IEnumerable<DgwmWorkflowReviewLine> domainModels)
        {
            return domainModels.Select(ToViewModel).ToList();
        }
    }
}