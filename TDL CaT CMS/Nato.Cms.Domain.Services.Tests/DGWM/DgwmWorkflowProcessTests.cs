using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DGWM;

namespace Nato.Cms.Domain.Services.Tests.DGWM
{
    /// <summary>
    /// Unit tests for <see cref="DgwmWorkflowProcess"/>.
    /// </summary>
    [TestClass]
    public class DgwmWorkflowProcessTests
    {
        /// <summary>
        /// Ensures <see cref="DgwmWorkflowProcess.RetractReview"/> correctly retracts when there
        /// is a previous <see cref="DgwmWorkflowReviewLine"/> to retract to.
        /// </summary>
        [TestMethod]
        public void RetractReview_HasPreviousReview_Retracts()
        {
            // Arrange: Create the workflow to perform the retract on.
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUser());

            // Arrange: Create the previous reviewer that should become the new reviewer after retracting.
            var previousReviewerLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Approved,
                UserModels.GetValidUser())
            {
                Workflow = workflow,
                Order = 1
            };

            // Arrange: Create the current reviewer who the review will be retracted from.
            var currentReviewerLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Reviewing,
                UserModels.GetValidUser())
            {
                Workflow = workflow,
                Order = 2
            };

            // Arrange: Add the reviewers to the workflow and create the process object.
            workflow.ReviewerLines = new[] { previousReviewerLine, currentReviewerLine };
            var workflowProcess = new DgwmWorkflowProcess(workflow);

            // Act.
            workflowProcess.RetractReview();

            // Assert.
            Assert.AreEqual(previousReviewerLine, workflowProcess.Workflow.GetReviewingReviewLine());
        }

        /// <summary>
        /// Ensures <see cref="DgwmWorkflowProcess.RetractReview"/> throws if there is no previous
        /// <see cref="DgwmWorkflowReviewLine"/> to retract to.
        /// </summary>
        [TestMethod]
        public void RetractReview_NoPreviousReview_Throws()
        {
            // Arrange: Create the workflow to perform the retract on.
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUser());

            // Arrange: Create the current reviewer who the review will be retracted from.
            var singleReviewLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Reviewing,
                UserModels.GetValidUser())
            {
                Workflow = workflow,
                Order = 1
            };

            // Arrange: Add the reviewer to the workflow and create the process object.
            workflow.ReviewerLines = new[] { singleReviewLine };
            var workflowProcess = new DgwmWorkflowProcess(workflow);

            // Act and assert.
            try
            {
                workflowProcess.RetractReview();
                Assert.Fail($"{nameof(RetractReviewException)} not thrown.");
            }
            catch (RetractReviewException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures <see cref="DgwmWorkflowProcess.RetractReview"/> throws if there is no current
        /// <see cref="DgwmWorkflowReviewLine"/> to retract from.
        /// </summary>
        [TestMethod]
        public void RetractReview_NoCurrentReview_Throws()
        {
            // Arrange: Create the workflow to perform the retract on.
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUser());

            // Arrange: Create a review line that has already finished their review (i.e. the workflow has finished).
            var singleReviewLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Approved,
                UserModels.GetValidUser())
            {
                Workflow = workflow,
                Order = 1
            };

            // Arrange: Add the completed review line to the workflow and create the process object.
            workflow.ReviewerLines = new[] { singleReviewLine };
            var workflowProcess = new DgwmWorkflowProcess(workflow);

            // Act and assert.
            try
            {
                workflowProcess.RetractReview();
                Assert.Fail($"{nameof(RetractReviewException)} not thrown.");
            }
            catch (RetractReviewException)
            {
                // Expected.
            }
        }
    }
}
