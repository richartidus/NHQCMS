using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class DgwmNewContributerViewModel
    {
        /// <summary>
        /// The id of the workflow that the contributer will be added to
        /// </summary>
        public int WorkflowId { get; set; }

        /// <summary>
        /// The id of the contributer
        /// </summary>
        public int ContributerId { get; set; }

        /// <summary>
        /// List of contributers that can be selected from
        /// </summary>
        public SelectList Contributers { get; set; }

        /// <summary>
        /// Constructor for the view model, constructs the view model for the provided workflow
        /// </summary>
        /// <param name="workFlowId">Workflow Id to add the contributer for</param>
        public DgwmNewContributerViewModel(int workFlowId)
        {

        }

        public DgwmNewContributerViewModel()
        { }
    }
}