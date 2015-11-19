using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Models.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing a DgwmWorkflow process
    /// </summary>
    public class DgwmWorkflowProcessViewModel
    {
        public int DocumentId { get; set; }

        /// <summary>
        /// Id of the workflow that the view model represents
        /// </summary>
        public int WorkFlowId { get; set; }

        /// <summary>
        /// A list of review lines that are attached to the workflow
        /// </summary>
        public List<DgwmWorkflowReviewLineViewModel> ReviewLines { get; set; }

        /// <summary>
        /// Current state of the workflow
        /// </summary>
        public DgwmWorkflowState State { get; set; }

        /// <summary>
        /// A boolean value as to whether the line is the active line
        /// </summary>
        public bool IsActiveReviewer { get; set; }

        /// <summary>
        /// A boolean value as to whether the process is to be shown as an editing view
        /// </summary>
        public bool IsEditing { get; set; }

        /// <summary>
        /// Contains a list of Ids of editable review lines by the current logged in user
        /// </summary>
        public List<int> EditableReviewLines { get; set; }

        /// <summary>
        /// A select list of the reviewers that a rejected document can be sent to
        /// </summary>
        public SelectList ReturnReviewers { get; set; }

        /// <summary>
        /// Containing the comment for any review that takes place
        /// </summary>
        [DataType(DataType.MultilineText)]
        public string Comment { get; set; }

        public int? SelectReviewerId { get; set; }

        public string Decision { get; set; }

        /// <summary>
        /// User that is currently logged into the system
        /// </summary>
        public User CurrentUser { get; set; }
    }
}