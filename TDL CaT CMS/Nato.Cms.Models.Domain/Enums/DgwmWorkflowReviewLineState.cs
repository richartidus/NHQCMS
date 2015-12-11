using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Enums
{
    /// <summary>
    /// Enum representing the possible states for a Dgwm Review Line.
    /// </summary>
    public enum DgwmWorkflowReviewLineState
    {
        /// <summary>
        /// No action has been assigned to the Review Line
        /// </summary>
        [Display(Name="Pending Action")]
        PendingAction = 0,

        /// <summary>
        /// The Review Line has been approved
        /// </summary>
        Approved = 1,

        /// <summary>
        /// The Review Line has been rejected
        /// </summary>
        Rejected = 2,

        /// <summary>
        /// The Review Line is currently being reviewed
        /// </summary>
        Reviewing = 3,

        /// <summary>
        /// Depicts that the review line was considered as allowing the document
        /// To be published
        /// </summary>
        Published = 4,

        /// <summary>
        /// No user has been assigned to the review line, and action is not required.
        /// </summary>
        [Display(Name="Not Required")]
        NotRequired = 5
    }

 
}
