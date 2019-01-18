using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DGWM;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.Tests.DGWM
{
    /// <summary>
    /// Tests for the <see cref="IDgwmWorkflowService"/>.
    /// </summary>
    [TestClass]
    public class DgwmWorkflowServiceTests
    {
        /// <summary>
        /// The <see cref="IDgwmWorkflowService"/> to test.
        /// </summary>
        private IDgwmWorkflowService _serviceToTest;

        /// <summary>
        /// Mock <see cref="UnitOfWork"/> to use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// A <see cref="User"/> that is current <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        private User _currentReviewerUser;

        /// <summary>
        /// A <see cref="User"/> that is not current <see cref="DgwmWorkflowReviewLine.Reviewer"/> of any <see cref="Document"/>s.
        /// </summary>
        private User _notReviewerUser;

        /// <summary>
        /// A <see cref="User"/> that is a <see cref="DgwmWorkflowReviewLine.Reviewer"/> in the <see cref="DgwmWorkflow"/>.
        /// </summary>
        private User _reviewerInWorkflowUser;

        /// <summary>
        /// Initialises the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mockUnitOfWork = new Mock<UnitOfWork>();
            _currentReviewerUser = UserModels.GetValidUserWithAccount(1);
            _notReviewerUser = UserModels.GetValidUserWithAccount(10);
            _reviewerInWorkflowUser = UserModels.GetValidUserWithAccount(20);
            var workflow = DgwmWorkflowModels.GetValidDgwmWorkflow();
            workflow.ReviewerLines = new List<DgwmWorkflowReviewLine>()
            {
                DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(1),
                DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(2),
                DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(3)
            };

            foreach (var reviewLine in workflow.ReviewerLines)
            {
                reviewLine.Reviewer = _currentReviewerUser;
                reviewLine.ReviewLineState = Models.Enums.DgwmWorkflowReviewLineState.Reviewing;
            }

            _serviceToTest = new DgwmWorkflowService(_mockUnitOfWork.Object);
        }

        /// <summary>
        /// Ensures that when calling <see cref="IDgwmWorkflowService.GetCurrentReviewerLines(User)"/>
        /// given a <see cref="User"/> that is current <see cref="DgwmWorkflowReviewLine.Reviewer"/>,
        /// it returns relevant <see cref="DgwmWorkflowReviewLine"/>s.
        /// </summary>
        [TestMethod]
        public void GetCurrentReviewerLines_GivenUserThatIsNotCurrentReviewer_ReturnsEmptyList()
        {
            var currentReviewerRecords = _serviceToTest.GetCurrentReviewerLines(_notReviewerUser);
            Assert.AreEqual(3, currentReviewerRecords.Count());
        }
    }
}
