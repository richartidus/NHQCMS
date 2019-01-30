using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentReviewerValidator"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentReviewerValidatorTests
    {
        /// <summary>
        /// The <see cref="IDeleteUserDocumentReviewerValidator"/> to test.
        /// </summary>
        private IDeleteUserDocumentReviewerValidator _validatorToTest;

        /// <summary>
        /// Mock <see cref="IDgwmWorkflowReviewLineService"/> for use in tests.
        /// </summary>
        private Mock<IDgwmWorkflowReviewLineService> _mockReviewWorkflowService;

        /// <summary>
        /// A <see cref="User"/> that is current <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        private User _currentReviewerUser;

        /// <summary>
        /// A <see cref="User"/> that is not current <see cref="DgwmWorkflowReviewLine.Reviewer"/> of any <see cref="Document"/>s.
        /// </summary>
        private User _notReviewerUser;

        /// <summary>
        /// Initialises the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _currentReviewerUser = UserModels.GetValidUserWithAccount(1);
            _notReviewerUser = UserModels.GetValidUserWithAccount(10);
            _mockReviewWorkflowService = new Mock<IDgwmWorkflowReviewLineService>();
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
            }

            _mockReviewWorkflowService.Setup(service => service.GetDgwmWorkflowReviewLinesForReviewer(_currentReviewerUser)).Returns(workflow.ReviewerLines.ToList());
            _mockReviewWorkflowService.Setup(service => service.GetDgwmWorkflowReviewLinesForReviewer(_notReviewerUser)).Returns(new List<DgwmWorkflowReviewLine>());
            _validatorToTest = new DeleteUserDocumentReviewerValidator(_mockReviewWorkflowService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentReviewerValidator"/> given null <see cref="IDgwmWorkflowService"/>,
        /// it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullIDgwmWorkflowService_ThrowsArgumentNullExcetpion()
        {
            try
            {
                var validator = new DeleteUserDocumentReviewerValidator(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("workflowReviewLineService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerValidator.CanBeDeleted(User)"/> given a <see cref="User"/> that is not current <see cref="DgwmWorkflowReviewLine.Reviewer"/>,
        /// it returns <see langword="true"/>.
        /// </summary>
        [TestMethod]
        public void CanBeDeleted_GivenUserThatIsNotReviewer_ReturnsTrue()
        {
            Assert.IsTrue(_validatorToTest.CanBeDeleted(_notReviewerUser));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerValidator.CanBeDeleted(User)"/> given a <see cref="User"/> that is current <see cref="DgwmWorkflowReviewLine.Reviewer"/>,
        /// it returns <see langword="false"/>.
        /// </summary>
        [TestMethod]
        public void CanBeDeleted_GivenUserThatIReviewer_ReturnsFalse()
        {
            Assert.IsFalse(_validatorToTest.CanBeDeleted(_currentReviewerUser));
        }
    }
}