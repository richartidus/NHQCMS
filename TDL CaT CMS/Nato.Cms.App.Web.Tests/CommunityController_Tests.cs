using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;
using Moq;
using Nato.Cms.Data.Repositories;
using System.Collections;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Models;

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
            var mockContext = new Mock<ICommunityRepository>();

            var controller = new CommunityController(mockContext.Object);
            var view = controller.Index() as ViewResult;

            Assert.AreEqual("Index", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for New
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewView_Test()
        {
            var mockContext = new Mock<ICommunityRepository>();

            var controller = new CommunityController(mockContext.Object);
            var view = controller.New() as ViewResult;

            Assert.AreEqual("New", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for Update
        /// </summary>
        [TestMethod]
        public void UpdateActionReturnsUpdateView_Test()
        {
            var mockContext = new Mock<ICommunityRepository>();
            var exampleId = 1;

            var controller = new CommunityController(mockContext.Object);
            var view = controller.Update(exampleId) as ViewResult;

            Assert.AreEqual("Update", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for Delete
        /// </summary>
        [TestMethod]
        public void DeleteActionReturnsDeleteView_Test()
        {
            var mockContext = new Mock<ICommunityRepository>();
            var exampleId = 1;

            var controller = new CommunityController(mockContext.Object);
            var view = controller.Delete(exampleId) as ViewResult;

            Assert.AreEqual("Delete", view.ViewName);
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void NewActionModelSaving_Test()
        {
            var testViewModels = new[]{
                new CommunityViewModel(){ Name = "EAPC" },
                new CommunityViewModel(){ Name = "PfP" }
            };

            var mockContext = new Mock<ICommunityRepository>();
            var passedObject = new Community("TemporaryName"); //Will hold the object passed to repository.Save()

            //When m_repository.Save is called using a Community object, run the callback.
            //Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Community>()))
                .Callback<Community>(passedToMethod => passedObject = passedToMethod);

            var controller = new CommunityController(mockContext.Object);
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
                new CommunityViewModel(){ Id = 1, Name = "EAPC" },
                new CommunityViewModel(){ Id = 2, Name = "PfP" }
            };

            var mockContext = new Mock<ICommunityRepository>();
            var passedObject = new Community("TemporaryName"); //Will hold the object passed to repository.Save()

            //When m_repository.Save is called using a Community object, run the callback.
            //Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockContext.Setup(repository => repository.Save(It.IsAny<Community>()))
                .Callback<Community>(passedToMethod => passedObject = passedToMethod);

            var controller = new CommunityController(mockContext.Object);
            foreach (var model in testViewModels)
            {
                controller.Update(model);

                Assert.AreEqual(model.Id, passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }

        /// <summary>
        /// Makes sure that the model that gets deleted is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void DeleteActionModelDeleting_Test()
        {
            var testModelIds = new[]{ 1, 2 };

            var mockContext = new Mock<ICommunityRepository>();
            var passedInt = default(int); //Will hold the id passed to repository.Delete()

            //When m_repository.Save is called using a Community object, run the callback.
            //Callback captures paramater passed to m_repository.Delete and stores it in local variable.
            mockContext.Setup(repository => repository.Delete(It.IsAny<int>()))
                .Callback<int>(passedToMethod => passedInt = passedToMethod);

            var controller = new CommunityController(mockContext.Object);
            foreach (var id in testModelIds)
            {
                controller.Delete(id, new FormCollection());
                Assert.AreEqual(id, passedInt);
            }
        }

    }
}
