using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Nato.Cms.Models.Domain;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using System.Web.Security;
using Nato.Cms.Data;
using System.Linq.Expressions;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Tests
{
    [TestClass]
    public class Review_Tests
    {
        /// <summary>
        /// Used to denote the current logged in user
        /// </summary>
        /// <returns>The user been referenced as a reviewer</returns>
        private IEnumerable<User> GetMockedUser()
        {
            var returnValue = new List<User>();
            var user = new User(1234);
            user.Email = "example@example.com";
            user.AspNetMembershipId = new Guid("12341234-1234-1234-1234-123412341234");
            returnValue.Add(user);

            return returnValue;
        }

        /// <summary>
        /// Generic user that has been referenced as a reviewer but is not deemed to be the current logged in user (used for testing invalid data)
        /// </summary>
        /// <returns>Returns an unrelated user for testing invalid data</returns>
        private IEnumerable<User> GetUnrelatedUser()
        {
            var returnValue = new List<User>();
            var user = new User(1234);
            user.Email = "user-should-not-show-up@example.com";
            user.AspNetMembershipId = new Guid("00000000-1234-1234-1234-123412341234");
            returnValue.Add(user);

            return returnValue;
        }

        /// <summary>
        /// Gets a sample dataset for a workflow.
        /// </summary>
        /// <returns>Good and Bad data</returns>
        private IEnumerable<DgwmWorkflow> GetWorkflow()
        {
            // valid document
            var imsDocument = new Ac322Document(
                2015,
                1234,
                Ac322DocumentSubType.Notice,
                new Community("test community", "tc", 789),
                It.IsAny<Group>(),
                GetMockedUser().FirstOrDefault(), // Make sure the user is the one used in the test 
                "test document number base",
                It.IsAny<DocumentOwner>(),
                It.IsAny<DocumentType>(),
                456 // Id of the document
            );

            // invalid document
            var unrelatedImsDocument = new Ac322Document(
                2015,
                1234,
                Ac322DocumentSubType.Notice,
                new Community("test community", "tc", 789),
                It.IsAny<Group>(),
                GetUnrelatedUser().FirstOrDefault(), // Make sure the user is the one used in the test 
                "test document number base",
                It.IsAny<DocumentOwner>(),
                It.IsAny<DocumentType>(),
                123 // Id of the document
            );

            // Use the correct user as users are not being tested here
            var dgwmClosedWorkFlow = new DgwmWorkflow(imsDocument, GetMockedUser().FirstOrDefault());
            // Close this state
            dgwmClosedWorkFlow.State = Cms.Models.Domain.Enums.DgwmWorkflowState.Closed;

            var dgwmWorkflows = new List<DgwmWorkflow>
            {
                // Valid state (should always show up)
                new DgwmWorkflow(imsDocument, GetMockedUser().FirstOrDefault()),
                // State for different user (should never show up)
                new DgwmWorkflow(unrelatedImsDocument, GetUnrelatedUser().FirstOrDefault()),
                // Closed state (should never show up)
                dgwmClosedWorkFlow 
            };

            return dgwmWorkflows;
        }

        private ReviewController GetMockedController()
        {
            var unitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            // Setup mocking of the membership services
            var mockMembershipService = new Mock<IMembershipService>();
            var mockMembershipUser = new Mock<MembershipUser>();
            mockMembershipUser.SetupGet(x => x.ProviderUserKey).Returns("12341234-1234-1234-1234-123412341234");
            mockMembershipService.Setup(set => set.GetUser()).Returns(mockMembershipUser.Object);

            // Setup mocking for the User repository (used in the GetCurrentUser() call)
            var mockUserRepository = new Mock<GenericRepository<User>>();
            mockUserRepository.Setup(set => set.Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>()))
                .Returns(GetMockedUser());

            // Setup mocking for the DGWM work-flow
            var mockDgwmWorkflowRepository = new Mock<GenericRepository<DgwmWorkflow>>();
            mockDgwmWorkflowRepository.Setup(set => set.Get(It.IsAny<bool>()))
                .Returns(GetWorkflow());

            // Add mock repositories to the unit of work
            unitOfWork.RegisterMockRepository(mockUserRepository.Object);
            unitOfWork.RegisterMockRepository(mockDgwmWorkflowRepository.Object);

            return new ReviewController(It.IsAny<ILogger>(), unitOfWork.Object, mockMembershipService.Object, MockObject.Get<IProfileService>());
        }


        /// <summary>
        /// The Dashboard should take the current logged in user to the a list of documents they have been referenced as a reviewer
        /// </summary>
        [TestMethod]
        public void Dashboard_DocumentsForCurrentLoggedInUser_DocumentsTheyHaveBeenReferencedAsAReviewer()
        {
            var controller = GetMockedController();

            var result = controller.Dashboard() as ViewResult;
            var model = result.Model as IEnumerable<DgwmWorkflow>;

            Assert.IsTrue(model.Where(m => m.Document.Id == 456).Any());
        }

        /// <summary>
        /// Check that the Dashboard does not return any old data (specifically work-flows that they are not included on)
        /// </summary>
        [TestMethod]
        public void Dashboard_DocumentsForCurrentLoggedInUser_DoesNotReturnUnrelatedWorkflows()
        {
            var controller = GetMockedController();

            var result = controller.Dashboard() as ViewResult;
            var model = result.Model as IEnumerable<DgwmWorkflow>;

            try
            {
                // Model should only contain a single work-flow (as GetWorkflow() only has one work-flow assigned to the current user)
                model.Single();
            }
            catch (InvalidOperationException)
            {
                Assert.Fail("Dashboard included review lines that should not have showed up (likely those not relating to the current logged in user or closed work-flows");
            }
        }

        /// <summary>
        /// The Dashboard should only return current workflows. Any closed workflows should not be included.
        /// </summary>
        [TestMethod]
        public void Dashboard_OnlyOpenWorkFlows_DoesNotReturnClosedWorkflows()
        {
            var controller = GetMockedController();

            var result = controller.Dashboard() as ViewResult;
            var model = result.Model as IEnumerable<DgwmWorkflow>;

            foreach (var item in model)
            {
                if (item.State == Cms.Models.Domain.Enums.DgwmWorkflowState.Closed)
                    Assert.Fail("Model should not contain closed work-flows!");
            }
        }
    }
}
