using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;
using Moq;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Models;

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
            var mockContext = RepositoryFacadeMocker.MockFacade().Object;

            var controller = new ClassificationController(mockContext);
            var view = controller.Index() as ViewResult;

            Assert.AreEqual("Index", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for New
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewView_Test()
        {
            var mockContext = RepositoryFacadeMocker.MockFacade();

            var controller = new ClassificationController(mockContext.Object);
            var view = controller.New() as ViewResult;

            Assert.AreEqual("New", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for Update
        /// </summary>
        [TestMethod]
        public void UpdateActionReturnsUpdateView_Test()
        {
            var mockContext = RepositoryFacadeMocker.MockFacade();
            var exampleId = 1;

            var controller = new ClassificationController(mockContext.Object);
            var view = controller.Update(exampleId) as ViewResult;

            Assert.AreEqual("Update", view.ViewName);
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void NewActionModelSaving_Test()
        {
            var testViewModels = new[]{
                new ClassificationViewModel(){ Name = "EAPC" },
                new ClassificationViewModel(){ Name = "PfP" }
            };

            var mockContext = new Mock<IClassificationRepository>();
            var passedObject = new Classification("TemporaryName", false); //Will hold the object passed to repository.Save()

            //When m_repository.Save is called using a Classification object, run the callback.
            //Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Classification>()))
                .Callback<Classification>(passedToMethod => passedObject = passedToMethod);
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockFacade.ClassificationRepository = mockContext.Object;
            var controller = new ClassificationController(mockFacade);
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
            var testViewModels = new[]{
                new ClassificationViewModel(){ Id = 1, Name = "EAPC" },
                new ClassificationViewModel(){ Id = 2, Name = "PfP" }
            };

            var mockContext = new Mock<IClassificationRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var passedObject = new Classification("TemporaryName", false); //Will hold the object passed to repository.Save()

            //When m_repository.Save is called using a Classification object, run the callback.
            //Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Classification>()))
                .Callback<Classification>(passedToMethod => passedObject = passedToMethod);
            mockFacade.ClassificationRepository = mockContext.Object;
            var controller = new ClassificationController(mockFacade);
            foreach (var model in testViewModels)
            {
                controller.Update(model);

                Assert.AreEqual(model.Id, passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }
    }
}