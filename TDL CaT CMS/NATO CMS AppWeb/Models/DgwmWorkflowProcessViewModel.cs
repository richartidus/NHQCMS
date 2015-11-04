using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing an ImsDocument
    /// </summary>
    public class DgwmWorkflowProcessViewModel
    {
       public int WorkfFlowId { get; set; }

       public List<DgwmWorkflowReviewLineViewModel> ReviewLines { get; set; }

    }
}