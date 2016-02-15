using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for <see cref="CommunityController"/> 
    /// </summary>
    [TestClass]
    public class CommunityController_Tests
    {
        /// <summary>
        /// Ensure the correct view is loaded for Index
        /// </summary>
        [TestMethod]
        public void IndexActionReturnsIndexView_Test()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();

            var controller = new CommunityController(
                MockObject.Get<ILogger>(), 
                mockContext.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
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
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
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
            var testViewModels = new[]
            {
                new CommunityViewModel { Name = "European Atlantic Partnership Council", Abbreviation = "EAPC" }, 
                new CommunityViewModel { Name = "Partnership for Peace", Abbreviation = "PfP" }
            };

            var mockContext = UnitOfWorkMocker.MockCommunitySetup();

            // Will hold the object passed to repository.Save()
            var passedObject = new Community("TemporaryName", "Abbrev");
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();

            // When m_repository.Save is called using a Community object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Community>()))
                .Callback<Community>(passedToMethod => passedObject = passedToMethod);

            mockFacade.RegisterMockRepository(mockContext.Object);

            var controller = new CommunityController(
                MockObject.Get<ILogger>(), 
                mockFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            foreach (var model in testViewModels)
            {
                controller.New(model);

                Assert.AreEqual(default(int), passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void UpdateActionModelSaving_Test()
        {
            var testViewModels = new[]
            {
                new CommunityViewModel { Name = "European Atlantic Partnership Council", Abbreviation = "EAPC" }, 
                new CommunityViewModel { Name = "Partnership for Peace", Abbreviation = "PfP" }
            };

            var mockRepository = UnitOfWorkMocker.MockCommunitySetup();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var passedObject = new Community("TemporaryName", "Abbrev");

                // Will hold the object passed to repository.Save()

            // When m_repository.Save is called using a Community object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockRepository.Setup(repository => repository.Save(It.IsAny<Community>()))
                .Callback<Community>(passedToMethod => passedObject = passedToMethod);
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new CommunityController(
                MockObject.Get<ILogger>(), 
                mockUnitOfWork.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            foreach (var model in testViewModels)
            {
                controller.Update(model);

                Assert.AreEqual(model.Id, passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }
    }
}
