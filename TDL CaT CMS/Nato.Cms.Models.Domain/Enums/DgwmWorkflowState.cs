using System;
using System.Collections.Generic;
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
            /// The workflow when it is under review
            /// </summary>
            UnderReview,

            /// <summary>
            /// The workflow when it has been closed
            /// </summary>
            Closed
        }
}
