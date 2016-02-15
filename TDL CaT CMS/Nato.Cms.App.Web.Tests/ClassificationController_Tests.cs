using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for <see cref="ClassificationController"/> 
    /// </summary>
    [TestClass]
    public class ClassificationController_Tests
    {
        /// <summary>
        /// Ensure the correct view is loaded for Index
        /// </summary>
        [TestMethod]
        public void IndexActionReturnsIndexView_Test()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            mockContext.RegisterMockRepository(new Mock<GenericRepository<Classification>>().Object);

            var controller = new ClassificationController(
                MockObject.Get<ILogger>(), 
                mockContext.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var view = controller.Index() as ViewResult;

            Assert.AreEqual("Index", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for New
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewView_Test()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            mockContext.RegisterMockRepository(new Mock<GenericRepository<Classification>>().Object);
            var controller = new ClassificationController(
                MockObject.Get<ILogger>(), 
                mockContext.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var view = controller.New() as ViewResult;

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
                new ClassificationViewModel() { Name = "EAPC" }, 
                new ClassificationViewModel() { Name = "PfP" }
            };

            var mockContext = new Mock<GenericRepository<Classification>>();

            // Will hold the object passed to repository.Save()
            var passedObject = new Classification("TemporaryName", false);

            // When m_repository.Save is called using a Classification object, run the callback.
            // Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Classification>()))
                .Callback<Classification>(passedToMethod => passedObject = passedToMethod);
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            mockFacade.RegisterMockRepository(mockContext.Object);
            var controller = new ClassificationController(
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
                new ClassificationViewModel() { Id = 1, Name = "EAPC" }, 
                new ClassificationViewModel() { Id = 2, Name = "PfP" }
            };

            var mockContext = new Mock<GenericRepository<Classification>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var passedObject = new Classification("TemporaryName", false);

                // Will hold the object passed to repository.Save()

            // When m_repository.Save is called using a Classification object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Classification>()))
                .Callback<Classification>(passedToMethod => passedObject = passedToMethod);
            mockFacade.RegisterMockRepository(mockContext.Object);
            var controller = new ClassificationController(
                MockObject.Get<ILogger>(), 
                mockFacade.Object, 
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
