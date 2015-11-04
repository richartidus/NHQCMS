using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing a DgwmWorkflow process
    /// </summary>
    public class DgwmWorkflowProcessViewModel
    {
        /// <summary>
        /// Id of the workflow that the view model represents
        /// </summary>
       public int WorkfFlowId { get; set; }

        /// <summary>
        /// A list of review lines that are attached to the workflow
        /// </summary>
       public List<DgwmWorkflowReviewLineViewModel> ReviewLines { get; set; }

    }
}