using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Class representing a Review Line for the Document Review process
    /// </summary>
    public class DgwmWorkflowReviewLineViewModel
    {
        /// <summary>
        /// Id of the review line
        /// </summary>
        public int ReviewLineID { get; set; }

        /// <summary>
        /// Id of the user that is reviewing the line
        /// </summary>
        public int? ReviewerID { get; set; }

        /// <summary>
        /// The name of the reviewer that is reviewing the line
        /// </summary>
        public string ReviewerName { get; set; }

        /// <summary>
        /// Gets the display string containing the reviewer name and the reviewer type.
        /// </summary>
        public string ReviewerDisplayName
        {
            get
            {
                return ReviewerName
                        + ", "
                        + EnumHelper.GetValueDisplayName<DgwmReviewerType>(ReviewerType);
            }
        }

        /// <summary>
        /// The type of reviewer that is reviewing the line
        /// </summary>
        public DgwmReviewerType ReviewerType { get; set; }

        /// <summary>
        /// The state of the line
        /// </summary>
        public DgwmWorkflowReviewLineState ReviewLineState { get; set; }

        /// <summary>
        /// A select list of the reviewers that are available
        /// </summary>
        public SelectList Reviewers { get; set; }

        /// <summary>
        /// A select list of the director user
        /// </summary>
        public SelectList Director { get; set; }

        /// <summary>
        /// A select list of the deputy director user
        /// </summary>
        public SelectList DeputyDirector { get; set; }

        /// <summary>
        /// A select list of the national co vice chairman
        /// </summary>
        public SelectList NationalCoViceChairman { get; set; }

        /// <summary>
        /// A select list of the DGIMS user.
        /// </summary>
        public SelectList Dgims { get; set; }

        /// <summary>
        /// A boolean value as to whether the view should allow editing of the line
        /// </summary>
        public bool EditReviewer { get; set; }

        /// <summary>
        /// The order in the list of review lines
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Boolean value as to whether the increase in order for the line should be allowed
        /// </summary>
        public bool AllowIncreaseOrder { get; set; }

        /// <summary>
        /// Boolean value as to whether the decrease in order for the line should be allowed
        /// </summary>
        public bool AllowDecreaseOrder { get; set; }

        /// <summary>
        /// Boolean value as to whether the review line is the current review line
        /// </summary>
        public bool IsCurrentReviewLine { get; set; }

        /// <summary>
        /// Comments against a review line
        /// </summary>
        public List<DgwmWorkflowComment> Comments { get; set; }

        /// <summary>
        /// Stores the current logged in user
        /// </summary>
        public User CurrentUser { get; set; }

        /// <summary>
        /// Contains the names of all the reviewers who are marked as Reviewers
        /// </summary>
        public List<string> iHubPublishingReviewerNames { get; set; }

        /// <summary>
        /// True if the current logged in user should review the workflow
        /// </summary>
        public bool CanEditComments { get; set; }
    }
}
