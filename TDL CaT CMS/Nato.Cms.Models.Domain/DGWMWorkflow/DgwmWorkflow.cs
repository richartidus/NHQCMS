using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Drawing.Charts;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain.DGWMWorkflow
{
    /// <summary>
    /// An object representing the workflow for a document within the DGWM cycle
    /// </summary>
    public class DgwmWorkflow : DataStoreEntityBase
    {
        /// <summary>
        /// The document that the workflow has been created for
        /// </summary>
        public virtual ImsDocument Document { get; private set; }

        /// <summary>
        /// The state that the workflow is current in.
        /// </summary>
        public DgwmWorkflowState State { get; set; }

        /// <summary>
        /// An enumerable object of reviewers that are to review the document
        /// </summary>
        public virtual ICollection<DgwmWorkflowReviewLine> ReviewerLines { get; set; }

        /// <summary>
        /// Create a new workflow, providing the document that the workflow is for
        /// </summary>
        /// <param name="document">Document to create the new workflow for</param>
        /// <param name="user">Current logged in user, to set orginator to default</param>
        public DgwmWorkflow(ImsDocument document, User user)
        {
            if (document == null)
            {
             throw new ArgumentNullException("document", "Document cannot be null");
            }

            if (document.Id == 0)
            {
                throw new ArgumentException("Document has not yet been created.");
            }
            Document = document;
            ConstructReviewerLines(user);
            State = DgwmWorkflowState.Starting;
        }

        /// <summary>
        /// Retrieve an existing workflow from the database
        /// </summary>
        /// <param name="id">Id of the workflow, to retrieve it from the database</param>
        protected DgwmWorkflow()
        { }

        /// <summary>
        /// Increase a reviewer's order in the list of reviewer lines
        /// </summary>
        /// <param name="reviewLineId">Id of the user to increase order for</param>
        public void IncreaseReviewerOrder(int reviewLineId)
        {
            var reviewLine = ReviewerLines.FirstOrDefault(l => l.Id == reviewLineId);
            if (reviewLine != null && reviewLine.ReviewerType != DgwmReviewerType.Originator)
            {
                if (reviewLine.Order > 1)
                {
                    var reviewLineToSwap = ReviewerLines.FirstOrDefault(l => l.Order == reviewLine.Order - 1);
                    if (reviewLineToSwap != null)
                    {
                        ExchangeOrder(reviewLine, reviewLineToSwap);
                    }
                }
            }

        }

        /// <summary>
        /// Exchange the order of two review lines
        /// </summary>
        /// <param name="reviewLineLeft">Review line left to exchange order for</param>
        /// <param name="reviewLineRight">Review line right to exchange order for</param>
        private void ExchangeOrder(DgwmWorkflowReviewLine reviewLineLeft, DgwmWorkflowReviewLine reviewLineRight)
        {
            var tempList = ReviewerLines.ToList();
            var leftIndex = tempList.IndexOf(reviewLineLeft);
            var rightIndex = tempList.IndexOf(reviewLineRight);
            int leftOrder = reviewLineLeft.Order;
            int rightOrder = reviewLineRight.Order;
            tempList[rightIndex].Order = leftOrder;
            tempList[leftIndex].Order = rightOrder;
            ReviewerLines = tempList.OrderBy(l => l.Order).ToList();
        }

        /// <summary>
        /// Lower a reviewer's order in the list of reviewer lines
        /// </summary>
        /// <param name="reviewLineId">Id of the user to lower order for</param>
        public void DecreaseReviewerOrder(int reviewLineId)
        {
            var reviewLine = ReviewerLines.FirstOrDefault(l => l.Id == reviewLineId);
            if (reviewLine != null && reviewLine.ReviewerType != DgwmReviewerType.Originator)
            {
                if (reviewLine.Order < ReviewerLines.Count)
                {
                    var reviewLineToSwap = ReviewerLines.FirstOrDefault(l => l.Order == reviewLine.Order + 1);
                    if (reviewLineToSwap != null)
                    {
                        ExchangeOrder(reviewLine, reviewLineToSwap);
                    }
                }
            }
        }

        /// <summary>
        /// Create a new list of Review Lines and assign them to the ReviewerLines property
        /// </summary>
        /// <param name="user">Currently logged in user, to assign as the originator immediately</param>
        private void ConstructReviewerLines(User user)
        {
            var reviewLines = new List<DgwmWorkflowReviewLine>()
            {
                (new DgwmWorkflowReviewLine(DgwmReviewerType.Originator, DgwmWorkflowReviewLineState.Approved, user)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.ActionOfficer)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.StaffAssistant)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.Contributor)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.GroupSecretary)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.BranchHead)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.C3BSecretary)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.GroupChairman)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.DeputyDirector)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.NationalCoViceChairman)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.Director)),
                (new DgwmWorkflowReviewLine(DgwmReviewerType.IHubPublishing))
            };

            var startIndex = 1;
            foreach (var line in reviewLines)
            {
                line.Order = startIndex;
                startIndex++;
            }

            ReviewerLines = reviewLines.OrderBy(line => line.Order).ToList();
        }

        /// <summary>
        /// Get the user who started the workflow
        /// </summary>
        /// <returns>Returns the user who started the workflow</returns>
        public int? GetOriginatorUser()
        {
            var userId = ReviewerLines.Where(line => line.ReviewerType == DgwmReviewerType.Originator)
                .Select(originator => originator.ReviewerId)
                .FirstOrDefault();
            return userId;
        }

        /// <summary>
        /// Get the current reviewer
        /// </summary>
        /// <returns>User who is pending action on a document</returns>
        public int? GetCurrentReviewer()
        {
            var reviewerId =  ReviewerLines
                 .Where(line => line.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing)
                .Select(reviewer => reviewer.ReviewerId)
                .FirstOrDefault();

            return reviewerId;
        }

        /// <summary>
        /// Retrieve a review line of a certain reviewer type
        /// </summary>
        /// <param name="reviewerType">Reviewer type to retrieve workflow review line for</param>
        /// <returns>Review Line, retrieved by a provided reviewer type</returns>
        public DgwmWorkflowReviewLine GetReviewLineOfReviewType(DgwmReviewerType reviewerType)
        {
            return ReviewerLines
                .FirstOrDefault(line => line.ReviewerType == reviewerType);
        }

        /// <summary>
        /// Get the <see cref="Group"/> that the latest revision was submitted to
        /// </summary>
        /// <returns>Group of the latest revision</returns>
        public Group GetGroup()
        {
            return Document.SubmittedTo();
        }
    }
}
