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
       public int WorkFlowId { get; set; }

        /// <summary>
        /// A list of review lines that are attached to the workflow
        /// </summary>
       public List<DgwmWorkflowReviewLineViewModel> ReviewLines { get; set; }

        /// <summary>
        /// A boolean value indicating whether or not the currently logged in user is the originator of the document.
        /// </summary>
       public bool UserIsOriginator { get; set; }

       /// <summary>
       /// A boolean value as to whether the line is the active line
       /// </summary>
       public bool IsActiveReviewer { get; set; }

        /// <summary>
        /// A boolean value as to whether the process is to be shown as an editing view
        /// </summary>
       public bool IsEditing { get; set; }

    }
}