using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.DGWM
{
    /// <summary>
    /// An exception representing an invalid operation wtihin the workflow
    /// </summary>
    public class WorkflowInvalidOperationException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowInvalidOperationException"/> class.
        /// </summary>
        /// <param name="message">The message to attach to the exception.</param>
        public WorkflowInvalidOperationException(string message)
            : base(message)
        {
        }
    }

    /// <summary>
    /// Represents a workflow process for a document within the DGWM
    /// </summary>
    public class DgwmWorkflowProcess
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowProcess"/> class.
        /// Creates a new workflow process and workflow object using the document provided
        /// </summary>
        /// <param name="document">Document to start the review process for</param>
        /// <param name="originatorUser">User to be the originator of the document</param>
        public DgwmWorkflowProcess(ImsDocument document, User originatorUser)
        {
            if (document == null)
            {
                throw new ArgumentNullException("document", "Document cannot be null.");
            }

            if (document.Id == 0)
            {
                throw new ArgumentException("Document has not been saved.");
            }

            Workflow = new DgwmWorkflow(document, originatorUser);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowProcess"/> class.
        /// Creates a new Workflow Process wrapper, providing it an existing workflow object
        /// </summary>
        /// <param name="workflow">Constructed workflow to build</param>
        public DgwmWorkflowProcess(DgwmWorkflow workflow)
        {
            if (workflow == null)
            {
                throw new ArgumentNullException("workflow", "Workflow cannot be null.");
            }

            Workflow = workflow;
        }

        /// <summary>
        /// Gets or sets an enum for the action type chosen by a rejectee.
        /// </summary>
        public ReviewActionType ActionType { get; set; }

        /// <summary>
        /// Gets or sets the selected reviewer to start the review process from.
        /// </summary>
        public int? SelectedReviewer { get; set; }

        /// <summary>
        /// Gets the workflow that is being used for the current document
        /// </summary>
        public DgwmWorkflow Workflow { get; private set; }

        /// <summary>
        /// Adds a contributer to the workflow process. The contributer is added underneath the contributer with the highest order wtihin the review lines.
        /// </summary>
        /// <param name="user">User to add as a Review Line</param>
        public void AddContributer(User user)
        {
            var newReviewLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.PendingAction,
                user);
            AddReviewLineToWorkflow(newReviewLine);
        }

        /// <summary>
        /// Return all the review lines of a certain type
        /// </summary>
        /// <param name="type">Type of review lines to return</param>
        /// <returns>Return</returns>
        public IEnumerable<DgwmWorkflowReviewLine> GetReviewLinesOfType(DgwmReviewerType type)
        {
            return Workflow.ReviewerLines.Where(m => m.ReviewerType == type);
        }

        /// <summary>
        /// Retrieve a review line of a certain reviewer type
        /// </summary>
        /// <param name="reviewerType">Reviewer type to retrieve workflow review line for</param>
        /// <returns>Review Line, retrieved by a provided reviewer type</returns>
        public DgwmWorkflowReviewLine GetReviewLineOfReviewType(DgwmReviewerType reviewerType)
        {
            return Workflow.ReviewerLines
                .FirstOrDefault(line => line.ReviewerType == reviewerType);
        }

        /// <summary>
        /// Add a review line to the workflow, calculating its order depending on the state of the workflow
        /// </summary>
        /// <param name="reviewLine">Review line to add to the workflow</param>
        private void AddReviewLineToWorkflow(DgwmWorkflowReviewLine reviewLine)
        {
            switch (Workflow.State)
            {
                case DgwmWorkflowState.UnderReview:
                    var currentReviewer = GetCurrentViewLine();
                    if (currentReviewer != null)
                    {
                        reviewLine.Order = currentReviewer.Order + 1;
                    }
                    else
                    {
                        throw new WorkflowInvalidOperationException("Cannot find the current reviewer.");
                    }

                    break;

                case DgwmWorkflowState.ConfirmingLines:
                    reviewLine.Order = 2;
                    break;

                case DgwmWorkflowState.iHubPublishing:
                    throw new WorkflowInvalidOperationException(
                        "Cannot add a contributer when the current reviewer is the iHubPublishing group.");
            }

            UpdateReviewLineOrder(reviewLine);
        }

        /// <summary>
        /// Add an empty contributer review line to the current workflow
        /// </summary>
        public void AddContributerReviewLine()
        {
            var newReviewLine = new DgwmWorkflowReviewLine(DgwmReviewerType.Contributor);
            AddReviewLineToWorkflow(newReviewLine);
        }

        /// <summary>
        /// Update the order of the review lines based on the review line provided. Review Lines with an Order property greater than the
        /// review line provided will have their order increased by 1.
        /// </summary>
        /// <param name="updatedReviewLine">Review Line to re-order the </param>
        private void UpdateReviewLineOrder(DgwmWorkflowReviewLine updatedReviewLine)
        {
            foreach (var reviewLine in Workflow.ReviewerLines)
            {
                if (reviewLine.Order >= updatedReviewLine.Order)
                {
                    reviewLine.Order++;
                }
            }

            Workflow.ReviewerLines.Add(updatedReviewLine);
        }

        /// <summary>
        /// Modify the list of reviewers to associate roles from the Global CMS Roles
        /// </summary>
        /// <param name="globalRoles">List of global roles to append to list of reviewers</param>
        public void ConstructDefaultReviewersFromGlobalRoles(IEnumerable<CmsGlobalRole> globalRoles)
        {
            if (globalRoles == null || globalRoles.Any(m => m == null))
            {
                throw new ArgumentNullException("globalRoles", "Global Roles cannot be null.");
            }

            var deputyDirector = globalRoles.FirstOrDefault(r => r.Role == GlobalRole.DeputyDirector);
            var director = globalRoles.FirstOrDefault(r => r.Role == GlobalRole.Director);
            var nationalViceChair = globalRoles.FirstOrDefault(r => r.Role == GlobalRole.NationalCoViceChairman);
            var dgims = globalRoles.FirstOrDefault(r => r.Role == GlobalRole.Dgims);

            if (deputyDirector == null)
            {
                throw new ArgumentException("No Deputy Director Global Role associated.");
            }

            if (director == null)
            {
                throw new ArgumentException("No Director Global Role associated.");
            }

            if (nationalViceChair == null)
            {
                throw new ArgumentException("No National Co Vice Chairman Global Role associated.");
            }

            if (dgims == null)
            {
                throw new ArgumentException("No DGIMS Global Role associated.");
            }

            GetReviewLineOfReviewType(DgwmReviewerType.DeputyDirector).Reviewer = deputyDirector.User;
            GetReviewLineOfReviewType(DgwmReviewerType.DeputyDirector).Readonly = true;

            GetReviewLineOfReviewType(DgwmReviewerType.Director).Reviewer = director.User;
            GetReviewLineOfReviewType(DgwmReviewerType.Director).Readonly = true;

            GetReviewLineOfReviewType(DgwmReviewerType.NationalCoViceChairman).Reviewer = nationalViceChair.User;
            GetReviewLineOfReviewType(DgwmReviewerType.NationalCoViceChairman).Readonly = true;

            GetReviewLineOfReviewType(DgwmReviewerType.Dgims).Reviewer = dgims.User;
            GetReviewLineOfReviewType(DgwmReviewerType.DeputyDirector).Readonly = true;
        }

        /// <summary>
        /// Close the document review process
        /// </summary>
        public void CloseWorkflow()
        {
            ChangeState(DgwmWorkflowState.Closed);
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
        /// <param name="orderNumber">The Order Number of the review line to increase order for</param>
        public void IncreaseReviewLineOrder(int orderNumber)
        {
            Workflow.IncreaseReviewerOrder(orderNumber);
        }

        /// <summary>
        /// Decrease the order of a Review Line
        /// </summary>
        /// <param name="orderNumber">The Order Number of the review line to decrease order for</param>
        public void DecreaseReviewerOrder(int orderNumber)
        {
            Workflow.DecreaseReviewerOrder(orderNumber);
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
            }
        }

        /// <summary>
        /// Progress the workflow to the next available reviewer. If no reviewers exit, close the workflow
        /// </summary>
        public void ProgressWorkflow()
        {
            var currentLine = GetCurrentViewLine();
            if (currentLine.ReviewerType != DgwmReviewerType.IHubPublishing)
            {
                var nextLine =
                    Workflow.ReviewerLines.OrderBy(m => m.Order).FirstOrDefault(
                        rl => rl.Order > currentLine.Order
                              && rl.Reviewer != null);
                if (nextLine != null)
                {
                    ChangeReviewLineStatus(currentLine.Id, DgwmWorkflowReviewLineState.Approved);
                    AssignActiveReviewer(nextLine.Id);
                }
                else
                {
                    var iHubPublishing =
                        Workflow.ReviewerLines.FirstOrDefault(rl => rl.ReviewerType == DgwmReviewerType.IHubPublishing);
                    if (iHubPublishing != null)
                    {
                        ChangeReviewLineStatus(currentLine.Id, DgwmWorkflowReviewLineState.Approved);
                        AssignActiveReviewer(iHubPublishing.Id);
                        ChangeState(DgwmWorkflowState.iHubPublishing);
                    }
                }
            }
            else
            {
                ChangeReviewLineStatus(currentLine.Id, DgwmWorkflowReviewLineState.Approved);
                ChangeState(DgwmWorkflowState.Closed);
            }
        }

        /// <summary>
        /// Progress the workflow to the next available reviewer. If no reviewers exit, close the workflow
        /// </summary>
        /// <param name="reviewLineId">The Id of the review line to start the review process from.</param>
        public void StartReviewSequenceFromSelectedReviewer(int reviewLineId)
        {
            var currentLine = GetCurrentViewLine();
            if (currentLine.ReviewerType != DgwmReviewerType.IHubPublishing)
            {
                var nextLine =
                    Workflow.ReviewerLines.SingleOrDefault(line => line.Id == reviewLineId);
                if (nextLine != null)
                {
                    ChangeReviewLineStatus(currentLine.Id, DgwmWorkflowReviewLineState.Approved);
                    AssignActiveReviewer(nextLine.Id);
                }
                else
                {
                    var iHubPublishing =
                        Workflow.ReviewerLines.FirstOrDefault(rl => rl.ReviewerType == DgwmReviewerType.IHubPublishing);
                    if (iHubPublishing != null)
                    {
                        ChangeReviewLineStatus(currentLine.Id, DgwmWorkflowReviewLineState.Approved);
                        AssignActiveReviewer(iHubPublishing.Id);
                        ChangeState(DgwmWorkflowState.iHubPublishing);
                    }
                }
            }
            else
            {
                ChangeReviewLineStatus(currentLine.Id, DgwmWorkflowReviewLineState.Approved);
                ChangeState(DgwmWorkflowState.Closed);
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
                    ChangeState(DgwmWorkflowState.UnderReview);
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

            Workflow.ReviewerLines.Clear();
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

        /// <summary>
        /// Retracts the current <see cref="DgwmWorkflowReviewLine"/> to the previous reviewer.
        /// </summary>
        /// <remarks>
        /// This does not commit changes to the data store.
        /// Ensure <see cref="Workflow"/> is saved after calling this method.
        /// </remarks>
        public void RetractReview()
        {
            var currentReviewLine = Workflow.GetReviewingReviewLine();
            if (currentReviewLine == null)
            {
                throw new RetractReviewException(
                    $"Cannot retract when there is no {nameof(DgwmWorkflowReviewLine)} with state " +
                    $"{nameof(DgwmWorkflowReviewLineState.Reviewing)}.");
            }

            var previousReviewLine = currentReviewLine.GetPreviousExcludingNotRequired();
            if (previousReviewLine == null)
            {
                throw new RetractReviewException(
                    $"Cannot retract when there is no previous {nameof(DgwmWorkflowReviewLine)} to retract to.");
            }

            currentReviewLine.ReviewLineState = DgwmWorkflowReviewLineState.PendingAction;
            previousReviewLine.ReviewLineState = DgwmWorkflowReviewLineState.Reviewing;
            Workflow.State = DgwmWorkflowState.UnderReview;
        }
    }
}
