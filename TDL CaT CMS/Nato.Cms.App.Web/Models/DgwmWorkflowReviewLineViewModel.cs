using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Class representing a Review Line for the Document Review process.
    /// </summary>
    public class DgwmWorkflowReviewLineViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the review line.
        /// </summary>
        public int ReviewLineID { get; set; }

        /// <summary>
        /// Gets or sets the Id of the user that is reviewing the line.
        /// </summary>
        public int? ReviewerID { get; set; }

        /// <summary>
        /// Gets or sets the name of the reviewer that is reviewing the line.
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
        /// Gets or sets the type of reviewer that is reviewing the line.
        /// </summary>
        public DgwmReviewerType ReviewerType { get; set; }

        /// <summary>
        /// Gets or sets the state of the line.
        /// </summary>
        public DgwmWorkflowReviewLineState ReviewLineState { get; set; }

        /// <summary>
        /// Gets or sets a select list of the reviewers that are available.
        /// </summary>
        public SelectList Reviewers { get; set; }

        /// <summary>
        /// Gets or sets a select list of the reviewers that are available.
        /// </summary>
        public SelectList ActionOfficers { get; set; }

        /// <summary>
        /// Gets or sets a select list of the director user.
        /// </summary>
        public SelectList Director { get; set; }

        /// <summary>
        /// Gets or sets a select list of the deputy director user.
        /// </summary>
        public SelectList DeputyDirector { get; set; }

        /// <summary>
        /// Gets or sets a select list of the national co vice chairman.
        /// </summary>
        public SelectList NationalCoViceChairman { get; set; }

        /// <summary>
        /// Gets or sets a select list of the DGIMS user.
        /// </summary>
        public SelectList Dgims { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the view should allow editing of the line.
        /// </summary>
        public bool EditReviewer { get; set; }

        /// <summary>
        /// Gets or sets the order in the list of review lines.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the increase in order for the line should be allowed.
        /// </summary>
        public bool AllowIncreaseOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the decrease in order for the line should be allowed.
        /// </summary>
        public bool AllowDecreaseOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the review line is the current review line.
        /// </summary>
        public bool IsCurrentReviewLine { get; set; }

        /// <summary>
        /// Gets or sets the comments against a review line.
        /// </summary>
        public List<DgwmWorkflowComment> Comments { get; set; }

        /// <summary>
        /// Gets or sets the current logged in user.
        /// </summary>
        public User CurrentUser { get; set; }

        /// <summary>
        /// Gets or sets the names of all the iHubPublishing reviewers.
        /// </summary>
        public List<string> iHubPublishingReviewerNames { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current logged in user should review the workflow.
        /// </summary>
        public bool CanEditComments { get; set; }
    }
}
