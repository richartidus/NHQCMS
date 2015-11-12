using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Common.Mail;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.Domain.Services.DGWM
{
    /// <summary>
    /// Represents a workflow process for a document within the DGWM
    /// </summary>
    public class DgwmWorkflowProcess
    {
        /// <summary>
        /// Used for sending out notifications to users within the system
        /// </summary>
        private INotificationService m_notificationService;

        /// <summary>
        /// Creates a new workflow process and workflow object using the document provided
        /// </summary>
        /// <param name="document">Document to start the review process for</param>
        /// <param name="originatorUser">User to be the originator of the document</param>
        /// <param name="mailHandler">From the controller, used to send mail to users within the system</param>
        public DgwmWorkflowProcess(ImsDocument document, User originatorUser, INotificationService notificationService)
        {
            m_notificationService = notificationService;

            if (document == null)
                throw new ArgumentNullException("document", "Document cannot be null.");

            if (document.Id == 0)
                throw new ArgumentException("Document has not been saved.");

            Workflow = new DgwmWorkflow(document, originatorUser);
        }

        /// <summary>
        /// Creates a new Workflow Process wrapper, providing it an existing workflow object
        /// </summary>
        /// <param name="workflow">Constructed workflow to build</param>
        public DgwmWorkflowProcess(DgwmWorkflow workflow, INotificationService notificationService)
            : this (workflow)
        {
            m_notificationService = notificationService;
        }

        /// <summary>
        /// Creates a new Workflow Process wrapper, providing it an existing workflow object
        /// </summary>
        /// <param name="workflow">Constructed workflow to build</param>
        public DgwmWorkflowProcess(DgwmWorkflow workflow)
        {
            if (workflow == null)
                throw new ArgumentNullException("workflow", "Workflow cannot be null.");
            Workflow = workflow;
        }

        /// <summary>
        /// The workflow that is being used for the current document
        /// </summary>
        public DgwmWorkflow Workflow { get; private set; }

        /// <summary>
        /// Close the document review process
        /// </summary>
        public void CloseWorkflow()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Change a specific review line's status
        /// </summary>
        /// <param name="reviewLineId">The Id of the review line to change the vote for</param>
        /// <param name="vote">Review status to change to the review line to</param>
        public void ChangeReviewLineStatus(int reviewLineId, DgwmWorkflowReviewLineState vote)
        {
            var reviewLine = Workflow.ReviewerLines.Single(r => r.Id == reviewLineId);
            if (reviewLine != null)
            {
                reviewLine.ReviewLineState = vote;
            }
        }

        /// <summary>
        /// Increase the order of a Review Line
        /// </summary>
        /// <param name="reviewLineId">The Id of the review line to increase order for</param>
        public void IncreaseReviewLineOrder(int reviewLineId)
        {
            Workflow.IncreaseReviewerOrder(reviewLineId);
        }

        /// <summary>
        /// Decrease the order of a Review Line
        /// </summary>
        /// <param name="reviewLineId">The Id of the review line to decrease order for</param>
        public void DecreaseReviewerOrder(int reviewLineId)
        {
            Workflow.DecreaseReviewerOrder(reviewLineId);
        }

        /// <summary>
        /// Return the current view line that is reviewing the document
        /// </summary>
        /// <returns>The current view line that is reviewing the document</returns>
        public DgwmWorkflowReviewLine GetCurrentViewLine()
        {
            var currentViewLine =
                Workflow.ReviewerLines
                    .FirstOrDefault(l => l.ReviewLineState == DgwmWorkflowReviewLineState.Reviewing);
            return currentViewLine;
        }

        /// <summary>
        /// Assign an active review line
        /// </summary>
        /// <param name="reviewLineId">Id of the review line to assign as active</param>
        public void AssignActiveReviewer(int reviewLineId)
        {
            var reviewLine =
                Workflow.ReviewerLines.FirstOrDefault(r => r.Id == reviewLineId);

            if (reviewLine != null)
            {
                reviewLine.ReviewLineState = DgwmWorkflowReviewLineState.Reviewing;
                Notify();
            }
        }

        /// <summary>
        /// Notify appropriate users of the system that activity has occurred
        /// </summary>
        private void Notify()
        {
            // Get the originator of the document
            // Get the current reviewer of the document
            // Send email to the originator stating that the workflow has new activity
            // Send an email to the current reviewer that they are now reviewing the document

            m_notificationService.SendNotification(
                Workflow.GetOriginatorUser(),
                Workflow.GetGroup(),
                Notification.Categories.Action,
                "New activity on document workflow",
                "Manage",
                "DocumentReview",
                Workflow.Id
                );

            m_notificationService.SendNotification(
                Workflow.GetCurrentReviewer(),
                Workflow.GetGroup(),
                Notification.Categories.Action,
                "A document is ready for your approval",
                "Manage",
                "DocumentReview",
                Workflow.Id
                );

        }

        /// <summary>
        /// Progress the workflow to the next available reviewer. If no reviewers exit, close the workflow
        /// </summary>
        public void ProgressWorkflow()
        {
            var currentLine = GetCurrentViewLine();
            if (currentLine != null)
            {
                var nextLine = Workflow.ReviewerLines.FirstOrDefault(rl => rl.Order > currentLine.Order
                                 && rl.ReviewerId != null);
                if (nextLine != null)
                {
                    ChangeReviewLineStatus(currentLine.Id, DgwmWorkflowReviewLineState.Approved);
                    AssignActiveReviewer(nextLine.Id);
                }
                else
                {
                    ChangeState(DgwmWorkflowState.Closed);
                }
            }
        }

        /// <summary>
        /// Constitutes a rejection of a workflow document from a user. Specifies the user to return the document to.
        /// </summary>
        /// <param name="reviewLineToDegressTo">Review Line id to return the document to</param>
        public void RegressWorkflow(int reviewLineToDegressTo)
        {
            var currentLine = GetCurrentViewLine();
            if (currentLine != null)
            {
                var lineToReturnTo = Workflow.ReviewerLines.FirstOrDefault(r => r.Id == reviewLineToDegressTo);
                if (lineToReturnTo != null)
                {
                    ChangeReviewLineStatus(currentLine.Id, DgwmWorkflowReviewLineState.Rejected);
                    AssignActiveReviewer(lineToReturnTo.Id);
                }
                else
                {
                    throw new ArgumentException("Review Line does not exist.", "reviewLineToDegressTo");
                }
            }
        }

        /// <summary>
        /// Replace the list of Review Lines within the workflow
        /// </summary>
        /// <param name="reviewLines">Review Lines to replace the existing workflow's with</param>
        public void AmmendReviewerLines(IEnumerable<DgwmWorkflowReviewLine> reviewLines)
        {
            var dgwmWorkflowReviewLines = reviewLines as IList<DgwmWorkflowReviewLine> ?? reviewLines.ToList();
            if (dgwmWorkflowReviewLines.Any(line => line == null))
            {
                throw new ArgumentNullException("reviewLines", "A review line cannot be null.");
            }
            Workflow.ReviewerLines = dgwmWorkflowReviewLines.ToList();
        }

        /// <summary>
        /// Change the state of the workflow
        /// </summary>
        /// <param name="state">State to change the workflow to</param>
        public void ChangeState(DgwmWorkflowState state)
        {
            Workflow.State = state;
        }

    }
}
