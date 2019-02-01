using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests
{
    [TestClass]
    public class Review_Tests
    {
        /// <summary>
        /// The Dashboard should take the current logged in user to the a list of documents they have been referenced as a reviewer
        /// </summary>
        [TestMethod]
        public void Dashboard_DocumentsForCurrentLoggedInUser_DocumentsTheyHaveBeenReferencedAsAReviewer()
        {
            var controller = GetMockedController();

            var result = controller.Dashboard() as ViewResult;
            var model = result.Model as IEnumerable<ReviewViewModel>;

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
            var model = result.Model as IEnumerable<ReviewViewModel>;

            Assert.IsFalse(model.Where(m => m.Document.Id == 123).Any());
        }

        /// <summary>
        /// Used to denote the current logged in user
        /// </summary>
        /// <returns>The user been referenced as a reviewer</returns>
        private IEnumerable<User> GetMockedUser()
        {
            var returnValue = new List<User>();
            var user = new User(1234);
            user.Email = "example@example.com";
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
                456); // Id of the document

            // Set action officer
            imsDocument.ActionOfficers = new List<User>()
            {
                UserModels.GetValidUserWithAccount()
            };

            // invalid document
            var unrelatedImsDocument = new Ac322Document(
                2015,
                1234,
                Ac322DocumentSubType.Notice,
                new Community("test community", "tc", 789),
                It.IsAny<Group>(),
                GetMockedUser().FirstOrDefault(), // Make sure the user is the one used in the test
                "test document number base",
                It.IsAny<DocumentOwner>(),
                It.IsAny<DocumentType>(),
                123); // Id of the document

            // Set action officer
            unrelatedImsDocument.ActionOfficers = new List<User>()
            {
                UserModels.GetValidUserWithAccount()
            };

            // Use the correct user as users are not being tested here
            var dgwmClosedWorkFlow = new DgwmWorkflow(imsDocument, GetMockedUser().FirstOrDefault());

            // Close this state
            dgwmClosedWorkFlow.State = Domain.Models.Enums.DgwmWorkflowState.Closed;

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

            // Setup mocking for the User repository (used in the GetCurrentUser() call)
            var mockUserRepository = new Mock<GenericRepository<User>>();
            mockUserRepository.Setup(
                set => set.Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(GetMockedUser());

            // Setup mocking for the DGWM work-flow
            var mockDgwmWorkflowRepository = new Mock<GenericRepository<DgwmWorkflow>>();
            mockDgwmWorkflowRepository.Setup(set => set.Get(It.IsAny<bool>()))
                .Returns(GetWorkflow());

            var mockNhqc3sGlobalRoles = new Mock<GenericRepository<Nhqc3sGlobalRole>>();
            mockNhqc3sGlobalRoles.Setup(set => set.Get(It.IsAny<bool>()))
                .Returns(new List<Nhqc3sGlobalRole>());

            // Add mock repositories to the unit of work
            unitOfWork.RegisterMockRepository(mockUserRepository.Object);
            unitOfWork.RegisterMockRepository(mockDgwmWorkflowRepository.Object);
            unitOfWork.RegisterMockRepository(mockNhqc3sGlobalRoles.Object);
            var reviewController = new ReviewController(
                It.IsAny<ILogger>(),
                unitOfWork.Object);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref reviewController);

            return reviewController;
        }
    }
}
