using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentReviewerRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserDocumentReviewerRequestBuilderTests
    {
        /// <summary>
        /// The <see cref="DeleteUserDocumentReviewerRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserDocumentReviewerRequestBuilder _builderToTest;

        /// <summary>
        /// Mock <see cref="IDgwmWorkflowService"/> for use in tests.
        /// </summary>
        private Mock<IDgwmWorkflowService> _mockReviewWorkflowService;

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
            _currentReviewerUser = UserModels.GetValidUserWithAccount(1);
            _notReviewerUser = UserModels.GetValidUserWithAccount(10);
            _reviewerInWorkflowUser = UserModels.GetValidUserWithAccount(20);
            _mockReviewWorkflowService = new Mock<IDgwmWorkflowService>();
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

            _mockReviewWorkflowService.Setup(service => service.GetReviewerLines(_currentReviewerUser)).Returns(new List<DgwmWorkflowReviewLine>());
            _mockReviewWorkflowService.Setup(service => service.GetReviewerLines(_notReviewerUser)).Returns(new List<DgwmWorkflowReviewLine>());
            _mockReviewWorkflowService.Setup(service => service.GetReviewerLines(_reviewerInWorkflowUser)).Returns(workflow.ReviewerLines.ToList());
            _mockReviewWorkflowService.Setup(service => service.GetCurrentReviewerLines(_currentReviewerUser)).Returns(workflow.ReviewerLines.ToList());
            _mockReviewWorkflowService.Setup(service => service.GetCurrentReviewerLines(_notReviewerUser)).Returns(new List<DgwmWorkflowReviewLine>());
            _mockReviewWorkflowService.Setup(service => service.GetCurrentReviewerLines(_reviewerInWorkflowUser)).Returns(new List<DgwmWorkflowReviewLine>());

            _builderToTest = new DeleteUserDocumentReviewerRequestBuilder(_mockReviewWorkflowService.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserDocumentReviewerRequestBuilder"/> given null <see cref="IDgwmWorkflowService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDgwmWorkflowService_ThrowsArgumentNullExcetpion()
        {
            try
            {
                var builder = new DeleteUserDocumentReviewerRequestBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("dgwmWorkflowService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerRequestBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var request = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerRequestBuilder.Build"/> given a <see cref="User"/> that is not current <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// it returns valid <see cref="DeleteUserDocumentReviewerRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNotCurrenttReviewer_ReturnsValidRequestObject()
        {
            var request = _builderToTest
                .SetUser(_notReviewerUser)
                .Build();

            Assert.IsTrue(request.CanBeDeleted);
            Assert.AreEqual(0, request.CurrentReviewerLines.Count());
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerRequestBuilder.Build"/> given a <see cref="User"/> that is current <see cref="DgwmWorkflowReviewLine.Reviewer"/>,
        /// it returns invalid <see cref="DeleteUserDocumentReviewerRequest"/> object.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsCurrentReviewer_ReturnsInvalidRequestObject()
        {
            var request = _builderToTest
                .SetUser(_currentReviewerUser)
                .Build();

            Assert.IsFalse(request.CanBeDeleted);
            Assert.AreEqual(3, request.CurrentReviewerLines.Count());
        }


        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserDocumentReviewerRequestBuilder.Build"/> given a <see cref="User"/> that is in the <see cref="DgwmWorkflow"/> as a future <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// it sets <see cref="DeleteUserDocumentReviewerRequest.ReviewerLines"/> correctly.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsReviewerInWorkflow_SetsReviewLinesInRequestObject()
        {
            var request = _builderToTest
                .SetUser(_reviewerInWorkflowUser)
                .Build();

            Assert.IsTrue(request.CanBeDeleted);
            Assert.AreEqual(3, request.ReviewerLines.Count());
        }
    }
}
