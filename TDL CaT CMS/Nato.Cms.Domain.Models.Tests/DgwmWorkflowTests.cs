using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the dgwmWorkflow object
    /// </summary>
    [TestClass]
    public class DgwmWorkflowTests
    {
        /// <summary>
        /// Test that providing a null object to the constructor throws an argument null exception
        /// </summary>
        [TestMethod]
        public void TestConstructorNullDocument()
        {
            try
            {
                var workflow = new DgwmWorkflow(null, UserModels.GetValidUser());
                Assert.Fail(); // If the test has got this far, the argument null exception was not thrown. Fail.
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("document", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="DgwmWorkflow.GetReviewingReviewLine"/> returns the current reviewer when the workflow is
        /// under review by someone.
        /// </summary>
        [TestMethod]
        public void GetReviewingReviewLine_HasCurrentReviewer_Returns()
        {
            // Create the reviewing review line we expect to be returned.
            var reviewingReviewLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Reviewing,
                UserModels.GetValidUser());

            // Create a workflow using the above line and add some other lines that should not be returned.
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUser())
            {
                ReviewerLines = new[]
                {
                    new DgwmWorkflowReviewLine(
                        DgwmReviewerType.Originator,
                        DgwmWorkflowReviewLineState.Approved,
                        UserModels.GetValidUser()),
                    reviewingReviewLine,
                    new DgwmWorkflowReviewLine(
                        DgwmReviewerType.Director,
                        DgwmWorkflowReviewLineState.PendingAction,
                        UserModels.GetValidUser())
                }
            };

            Assert.AreEqual(reviewingReviewLine, workflow.GetReviewingReviewLine());
        }

        /// <summary>
        /// Ensures <see cref="DgwmWorkflow.GetReviewingReviewLine"/> returns null if the workflow is not under review
        /// by anyone.
        /// </summary>
        [TestMethod]
        public void GetReviewingReviewLine_NotUnderReview_Null()
        {
            // Create a workflow which has been approved (is no longer under review by anyone).
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUser())
            {
                ReviewerLines = new[]
                {
                    new DgwmWorkflowReviewLine(
                        DgwmReviewerType.Contributor,
                        DgwmWorkflowReviewLineState.Approved,
                        UserModels.GetValidUser())
                }
            };

            Assert.IsNull(workflow.GetReviewingReviewLine());
        }
    }
}
