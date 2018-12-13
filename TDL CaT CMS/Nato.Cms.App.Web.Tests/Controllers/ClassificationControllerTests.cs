using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.Classifications;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Tests for <see cref="ClassificationController"/>
    /// </summary>
    [TestClass]
    public class ClassificationControllerTests
    {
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

            var controller = new ClassificationController(
                MockObject.Get<ILogger>(),
                mockContext.Object);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);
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
                mockContext.Object);
            var view = controller.New() as ViewResult;

            Assert.AreEqual("New", view.ViewName);
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void NewActionModelSaving_Test()
        {
            var classifications = new List<Classification>()
            {
                new Classification(ClassificationModels.GetValidClassification(1).Name, 0),
                ClassificationModels.GetValidClassification(),
                ClassificationModels.GetValidClassification(),
                new Classification("Public", 2)
            };

            var passedObject = new Classification("TemporaryName");

            var classificationRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(classifications);
            classificationRepository.Setup(repository => repository.Save(It.IsAny<Classification>()))
                .Callback<Classification>(passedToMethod => passedObject = passedToMethod);
            var mockFacade = new Mock<UnitOfWork>();

            var testViewModels = new[]
            {
                new NewClassificationViewModel() { Name = "EAPC" },
                new NewClassificationViewModel() { Name = "PfP" }
            };

            mockFacade.RegisterMockRepository(classificationRepository.Object);
            var controller = new ClassificationController(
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
                new UpdateClassificationViewModel { Id = 1, Name = "EAPC" },
                new UpdateClassificationViewModel { Id = 2, Name = "PfP" }
            };

            var mockContext = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(new[]
            {
                ClassificationModels.GetValidClassification(1),
                ClassificationModels.GetValidClassification(2),
                new Classification("Public", 3)
            });
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();

            // Will hold the object passed to repository.Save()
            var passedObject = new Classification("TemporaryName");

            // When m_repository.Save is called using a Classification object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Classification>()))
                .Callback<Classification>(passedToMethod => passedObject = passedToMethod);
            mockFacade.RegisterMockRepository(mockContext.Object);
            var controller = new ClassificationController(
                MockObject.Get<ILogger>(),
                mockFacade.Object);
            foreach (var model in testViewModels)
            {
                controller.Update(model);

                Assert.AreEqual(model.Id, passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }
    }
}
