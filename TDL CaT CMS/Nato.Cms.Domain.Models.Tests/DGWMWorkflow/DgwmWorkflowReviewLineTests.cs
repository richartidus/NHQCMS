using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.DGWMWorkflow
{
    /// <summary>
    /// Tests for <see cref="DgwmWorkflowReviewLine"/>.
    /// </summary>
    [TestClass]
    public class DgwmWorkflowReviewLineTests
    {
        /// <summary>
        /// Ensures <see cref="DgwmWorkflowReviewLine.GetPrevious()"/> returns null when the current
        /// line is the first in the workflow.
        /// </summary>
        [TestMethod]
        public void GetPrevious_First_Null()
        {
            // Arrange: Create workflow to add review lines to.
            var workflow = DgwmWorkflowModels.GetValidDgwmWorkflow();

            // Arrange: Create first review line.
            var firstReviewLine = new DgwmWorkflowReviewLine(1) { Order = 1, Workflow = workflow };

            // Arrange: Add the created line to the workflow.
            workflow.ReviewerLines = new List<DgwmWorkflowReviewLine>
            {
                firstReviewLine
            };

            // Act & Assert.
            Assert.IsNull(firstReviewLine.GetPrevious());
        }

        /// <summary>
        /// Ensures <see cref="DgwmWorkflowReviewLine.GetPrevious()"/> returns the previous review line
        /// when there is a previous review line.
        /// </summary>
        [TestMethod]
        public void GetPrevious_HasPrevious_ReturnsPrevious()
        {
            // Arrange: Create workflow to add review lines to.
            var workflow = DgwmWorkflowModels.GetValidDgwmWorkflow();

            // Arrange: Create review lines.
            var previousReviewLine = new DgwmWorkflowReviewLine(1) { Order = 1, Workflow = workflow };
            var currentReviewLine = new DgwmWorkflowReviewLine(2) { Order = 2, Workflow = workflow };

            // Arrange: Add the created lines to the workflow.
            workflow.ReviewerLines = new List<DgwmWorkflowReviewLine>
            {
                previousReviewLine, currentReviewLine
            };

            // Act.
            var returnedReviewLine = currentReviewLine.GetPrevious();

            // Assert.
            Assert.AreEqual(previousReviewLine, returnedReviewLine);
        }
    }
}
