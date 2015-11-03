using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain.DGWMWorkflow
{
    /// <summary>
    /// Class resembling a single review line in the workflow process
    /// </summary>
    public class DgwmDocumentReviewLine : DataStoreEntityBase
    {
        /// <summary>
        /// User who is currently reviewing the document
        /// </summary>
        public User Reviewer { get; set; }

        /// <summary>
        /// Type of reviewer
        /// </summary>
        public DgwmReviewerType ReviewerType { get; set; }

        /// <summary>
        /// Current state of the Review Line
        /// </summary>
        public DgwmWorkflowState State { get; set; }

        /// <summary>
        /// A list of comments against the Review Line
        /// </summary>
        public List<DgwmWorkflowComment> Comments { get; set; }

        /// <summary>
        /// Order of the Review Line in the current workflow process
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Creates a new Review Line
        /// </summary>
        protected DgwmDocumentReviewLine()
        {

        }
    }
}
