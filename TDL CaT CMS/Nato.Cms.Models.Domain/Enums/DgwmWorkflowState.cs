using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Enums
{
        /// <summary>
        /// Enum representing the state of a workflow
        /// </summary>
        public enum DgwmWorkflowState
        {
            /// <summary>
            /// The workflow is starting
            /// </summary>
            Starting,

            /// <summary>
            /// The workflow is currently in the confirming review lines stage
            /// </summary>
            [Display(Name="Confirming Reviewers")]
            ConfirmingLines,

            /// <summary>
            /// The workflow when it is under review
            /// </summary>
            [Display(Name="Under Review")]
            UnderReview,

            /// <summary>
            /// The workflow has been sent to users of the iHubPublishing for publishing
            /// </summary>
            [Display(Name = "Sent to iHub for Publishing")]
            iHubPublishing,

            /// <summary>
            /// The workflow when it has been closed
            /// </summary>
            Closed
        }
}
