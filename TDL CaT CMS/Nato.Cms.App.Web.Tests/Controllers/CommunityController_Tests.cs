using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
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
                mockContext.Object);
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
                mockContext.Object);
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
                new CommunityViewModel { Name = "New Community", Abbreviation = "NCB" },
                new CommunityViewModel { Name = "New Community 2", Abbreviation = "NCA" }
            };

            var mockContext = UnitOfWorkMocker.MockCommunitySetup();

            // Will hold the object passed to repository.Save()
            var passedObject = default(Community);
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();

            // When m_repository.Save is called using a Community object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Community>()))
                .Callback<Community>(passedToMethod => passedObject = passedToMethod);

            mockFacade.RegisterMockRepository(mockContext.Object);

            var controller = new CommunityController(
                MockObject.Get<ILogger>(),
                mockFacade.Object);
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
                new CommunityViewModel { Name = "Existing Community", Abbreviation = "NCB", Id = 1 },
                new CommunityViewModel { Name = "Existing Community 2", Abbreviation = "NCA", Id = 2 }
            };

            var mockRepository = UnitOfWorkMocker.MockCommunitySetup();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var passedObject = default(Community);

            // Will hold the object passed to repository.Save()

            // When m_repository.Save is called using a Community object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockRepository.Setup(repository => repository.Save(It.IsAny<Community>()))
                .Callback<Community>(passedToMethod => passedObject = passedToMethod);
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new CommunityController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object);
            foreach (var model in testViewModels)
            {
                controller.Update(model);

                Assert.AreEqual(model.Id, passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }
    }
}
