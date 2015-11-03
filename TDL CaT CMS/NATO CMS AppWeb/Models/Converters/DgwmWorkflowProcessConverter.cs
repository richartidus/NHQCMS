using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Responsible for the Conversion of the DgwmWorkflowProcess domain model to
    /// a view model, and vice versa.
    /// </summary>
    public class DgwmWorkflowProcessConverter
    {
        /// <summary>
        /// Convert the domain model to the view model
        /// </summary>
        /// <param name="domainModel">Domain model to convert to a view model</param>
        /// <returns>View model derived from the domain model</returns>
        public DgwmWorkflowProcessViewModel ToViewModel(DgwmWorkflowProcess domainModel)
        {
            var converter = new DgwmWorkflowReviewLineConverter();
            var viewModel = new DgwmWorkflowProcessViewModel()
            {
                DocumentId = domainModel.Workflow.Document.Id,
                ReviewLines = converter.ToViewModels(domainModel.Workflow.ReviewerLines).ToList()
            };
       
            return viewModel;
        }
    }
}