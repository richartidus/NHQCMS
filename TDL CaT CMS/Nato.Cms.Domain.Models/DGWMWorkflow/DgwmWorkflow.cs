using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.DGWMWorkflow
{
    /// <summary>
    /// An object representing the workflow for a document within the DGWM cycle.
    /// </summary>
    public class DgwmWorkflow : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflow"/> class.
        /// Create a new workflow, providing the document that the workflow is for.
        /// </summary>
        /// <param name="document">Document to create the new workflow for.</param>
        /// <param name="user">Current logged in user, to set orginator to default.</param>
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
        /// Initializes a new instance of the <see cref="DgwmWorkflow"/> class.
        /// </summary>
        protected DgwmWorkflow()
        {
        }

        /// <summary>
        /// Gets the document that the workflow has been created for.
        /// </summary>
        public virtual ImsDocument Document { get; private set; }

        /// <summary>
        /// Gets or sets the state that the workflow is current in.
        /// </summary>
        public DgwmWorkflowState State { get; set; }

        /// <summary>
        /// Gets or sets the sequence state of the review process.
        /// </summary>
        public ReviewSequenceState SequenceState { get; set; }

        /// <summary>
        /// Gets or sets an enumerable object of reviewers that are to review the document.
        /// </summary>
        public virtual ICollection<DgwmWorkflowReviewLine> ReviewerLines { get; set; }

        /// <summary>
        /// Method for updating the review line order.
        /// </summary>
        /// <returns>This <see cref="DgwmWorkflow"/>.</returns>
        /// <remarks>Called when a <see cref="DgwmWorkflowReviewLine"/> gets removed from the <see cref="DgwmWorkflow"/>.</remarks>
        public DgwmWorkflow UpdateReviewLineOrder()
        {
            ReviewerLines = ReviewerLines
                .OrderBy(line => line.Order)
                .ToList();

            var newReviewLines = new List<DgwmWorkflowReviewLine>();

            for (int i = 0; i < ReviewerLines.Count; i++)
            {
                var reviewLine = ReviewerLines.ElementAt(i);
                reviewLine.Order = i + 1;
                newReviewLines.Add(reviewLine);
            }

            ReviewerLines = newReviewLines;
            return this;
        }

        /// <summary>
        /// Method for moving the review workflow along to the next reviewer.
        /// </summary>
        /// <param name="skipSameReviewer">Optional parameter to specify whether or not to switch to the next unique reviewer or not.</param>
        /// <returns>This <see cref="DgwmWorkflow"/>.</returns>
        public DgwmWorkflow NextReviewer(bool skipSameReviewer = false)
        {
            var reviewingLine = GetReviewingReviewLine();
            var reviewingLines = ReviewerLines
                .OrderBy(line => line.Order)
                .ToList();
            for (int i = reviewingLine.Order; i < ReviewerLines.Count; i++)
            {
                if (reviewingLines.ElementAt(i).ReviewLineState == DgwmWorkflowReviewLineState.PendingAction ||
                    reviewingLines.ElementAt(i).ReviewLineState == DgwmWorkflowReviewLineState.Rejected)
                {
                    if (skipSameReviewer == true &&
                        reviewingLines.ElementAt(i).Reviewer == reviewingLine.Reviewer)
                    {
                        continue;
                    }

                    reviewingLine.ReviewLineState = DgwmWorkflowReviewLineState.NotRequired;
                    reviewingLines.ElementAt(i).ReviewLineState = DgwmWorkflowReviewLineState.Reviewing;
                    break;
                }
            }

            ReviewerLines = reviewingLines;
            return this;
        }

        /// <summary>
        /// Increase a reviewer's order in the list of reviewer lines.
        /// </summary>
        /// <param name="orderNumber">Order Number of the user to increase order for.</param>
        public void IncreaseReviewerOrder(int orderNumber)
        {
            var reviewLine = ReviewerLines.FirstOrDefault(l => l.Order == orderNumber);
            if (reviewLine != null && reviewLine.ReviewerType != DgwmReviewerType.Originator)
            {
                if (reviewLine.Order > 1)
                {
                    var reviewLineToSwap = reviewLine.GetPrevious();
                    if (reviewLineToSwap != null)
                    {
                        ExchangeOrder(reviewLine, reviewLineToSwap);
                    }
                }
            }
        }

        /// <summary>
        /// Lower a reviewer's order in the list of reviewer lines.
        /// </summary>
        /// <param name="orderNumber">Order Number of the user to lower order for.</param>
        public void DecreaseReviewerOrder(int orderNumber)
        {
            var reviewLine = ReviewerLines.FirstOrDefault(l => l.Order == orderNumber);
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
        /// Get the user who started the workflow.
        /// </summary>
        /// <returns>Returns the user who started the workflow.</returns>
        public int? GetOriginatorUser()
        {
            var userId = ReviewerLines.Where(line => line.ReviewerType == DgwmReviewerType.Originator)
                .Select(originator => originator.Reviewer.Id)
                .FirstOrDefault();
            return userId;
        }

        /// <summary>
        /// Get the <see cref="ReviewerLines"/> which is <see cref="DgwmWorkflowReviewLineState.Reviewing"/>.
        /// </summary>
        /// <returns>Line which is currently under review or null if not under review.</returns>
        public DgwmWorkflowReviewLine GetReviewingReviewLine()
        {
            return ReviewerLines.SingleOrDefault(line =>
                line.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing);
        }

        /// <summary>
        /// Get the <see cref="Group"/> that the latest revision was submitted to.
        /// </summary>
        /// <returns>Group of the latest revision.</returns>
        public Group GetGroup()
        {
            return Document.Group;
        }

        /// <summary>
        /// Exchange the order of two review lines.
        /// </summary>
        /// <param name="reviewLineLeft">Review line left to exchange order for.</param>
        /// <param name="reviewLineRight">Review line right to exchange order for.</param>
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
        /// Create a new list of Review Lines and assign them to the ReviewerLines property.
        /// </summary>
        /// <param name="user">Currently logged in user, to assign as the originator immediately.</param>
        private void ConstructReviewerLines(User user)
        {
            var reviewLines = new List<DgwmWorkflowReviewLine>();
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.Originator, DgwmWorkflowReviewLineState.Approved, user));

            foreach (var actionOfficer in Document.ActionOfficers)
            {
                reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.ActionOfficer, DgwmWorkflowReviewLineState.PendingAction, actionOfficer));
            }

            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.StaffAssistant));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.Contributor));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.GroupSecretary));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.BranchHead));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.C3BSecretary));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.GroupChairman));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.Dgims));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.DeputyDirector));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.NationalCoViceChairman));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.Director));
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.IHubPublishing));

            var startIndex = 1;
            foreach (var line in reviewLines)
            {
                line.Order = startIndex;
                startIndex++;
            }

            ReviewerLines = reviewLines.OrderBy(line => line.Order).ToList();
        }
    }
}
