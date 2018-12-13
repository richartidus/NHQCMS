using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.Communities;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Tests for <see cref="CommunityController"/>
    /// </summary>
    [TestClass]
    public class CommunityControllerTests
    {
        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<ICommunityService> _communityService;

        /// <summary>
        /// Intializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _communityService = new Mock<ICommunityService>();
        }

        /// <summary>
        /// Ensure the correct view is loaded for Index
        /// </summary>
        [TestMethod]
        public void IndexActionReturnsIndexView_Test()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            var userRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User>
                {
                    UserModels.GetValidUser()
                });
            mockContext.RegisterMockRepository(new Mock<GenericRepository<Classification>>().Object);
            mockContext.RegisterMockRepository(userRepo.Object);

            var controller = new CommunityController(
                MockObject.Get<ILogger>(),
                mockContext.Object,
                _communityService.Object);
            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);
            var view = controller.Index() as ViewResult;

            Assert.IsNotNull(view);
            Assert.AreEqual("Index", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for New
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewView_Test()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();

            var controller = new CommunityController(
                MockObject.Get<ILogger>(),
                mockContext.Object,
                _communityService.Object);
            var view = controller.New() as ViewResult;

            Assert.IsNotNull(view);
            Assert.AreEqual("New", view.ViewName);
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void NewActionModelSaving_Test()
        {
            // Arrange
            var testViewModel = new CommunityItemViewModel { Name = "New Community", Abbreviation = "NCB" };
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();

            // Act
            var controller = new CommunityController(
                MockObject.Get<ILogger>(),
                mockContext.Object,
                _communityService.Object);

            // Assert
            controller.New(testViewModel);
            _communityService.Verify(communityService => communityService.Save(It.IsAny<Community>()));
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void UpdateActionModelSaving_Test()
        {
            var testViewModels = new[]
            {
                new CommunityItemViewModel { Name = "North Atlantic Treaty Organisation", Abbreviation = "NCB", Id = 1 },
                new CommunityItemViewModel { Name = "North Atlantic Treaty Organisation", Abbreviation = "NCA", Id = 1 }
            };

            var mockRepository = UnitOfWorkMocker.MockCommunitySetup();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var passedObject = CommunityModels.GetValidCommunity();

            // Will hold the object passed to repository.Save()

            // When m_repository.Save is called using a Community object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockRepository.Setup(repository => repository.Save(It.IsAny<Community>()))
                .Callback<Community>(passedToMethod => passedObject = passedToMethod);
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            _communityService.Setup(service => service.Get(It.IsAny<int>(), false)).Returns(CommunityModels.GetValidCommunity());
            var controller = new CommunityController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                _communityService.Object);
            foreach (var model in testViewModels)
            {
                controller.Update(model);

                Assert.AreEqual(model.Id, passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }
    }
}
