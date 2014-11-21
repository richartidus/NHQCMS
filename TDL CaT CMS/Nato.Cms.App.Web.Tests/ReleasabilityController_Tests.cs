using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;
using Moq;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using System.Collections;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Models;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for <see cref="ReleasabilityController"/> 
    /// </summary>
    [TestClass]
    public class ReleasabilityController_Tests
    {
        /// <summary>
        /// Ensure the correct view is loaded for Index
        /// </summary>
        [TestMethod]
        public void IndexActionReturnsIndexView_Test()
        {
            var mockContext = RepositoryFacadeMocker.MockFacade();

            var controller = new ReleasabilityController(mockContext.Object);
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

            var controller = new ReleasabilityController(mockContext.Object);
            var view = controller.New() as ViewResult;

            Assert.AreEqual("New", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for Update
        /// </summary>
        [TestMethod]
        public void UpdateActionReturnsUpdateView_Test()
        {
            var mockContext = new Mock<IReleasabilityRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var exampleId = 1;

            mockContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns(new Releasability("Test"));
            mockFacade.ReleasabilityRepository = mockContext.Object;
            var controller = new ReleasabilityController(mockFacade);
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
                new ReleasabilityViewModel(){ Name = "EAPC" },
                new ReleasabilityViewModel(){ Name = "PfP" }
            };

            var mockReleasabilityContext = new Mock<IReleasabilityRepository>();
            var mockNationContext = new Mock<INationRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var passedObject = new Releasability("TemporaryName"); //Will hold the object passed to repository.Save()

            //When m_repository.Save is called using a Releasability object, run the callback.
            //Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockReleasabilityContext.Setup(repository => repository.Save(It.IsAny<Releasability>()))
                .Callback<Releasability>(passedToMethod => passedObject = passedToMethod);

            mockNationContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => { return new Nation("test", id); });

            mockFacade.NationRepository = mockNationContext.Object;
            mockFacade.ReleasabilityRepository = mockReleasabilityContext.Object;

            var controller = new ReleasabilityController(mockFacade);
            foreach (var model in testViewModels)
            {
                controller.New(model);

                Assert.AreEqual(default(int), passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }

        /// <summary>
        /// Tests to make sure communities are correctly saved in the model
        /// </summary>
        [TestMethod]
        public void NewActionModelCommunitiesSaving_Test()
        {
            var testViewModels = new[]{
                new ReleasabilityViewModel(){ Name = "EAPC",
                    CommunitiesList = new List<CheckableListTableViewModel>(){
                        new CheckableListTableViewModel(){ Id = 1, Label = "EAPC", Checked = true },
                        new CheckableListTableViewModel(){ Id = 2, Label = "Full NATO" }
                    }
                },
                new ReleasabilityViewModel(){ Name = "PfP",
                    CommunitiesList = new List<CheckableListTableViewModel>(){
                        new CheckableListTableViewModel(){ Id = 1, Label = "PfP" },
                        new CheckableListTableViewModel(){ Id = 2, Label = "Full NATO", Checked = true }
                    }
                }
            };

            var mockReleasabilityContext = new Mock<IReleasabilityRepository>();
            var mockCommunityContext = new Mock<ICommunityRepository>();

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var passedObject = new Releasability("TemporaryName"); //Will hold the object passed to repository.Save()

            //When m_repository.Save is called using a Releasability object, run the callback.
            //Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockReleasabilityContext.Setup(repository => repository.Save(It.IsAny<Releasability>()))
                .Callback<Releasability>(passedToMethod => passedObject = passedToMethod);

            mockCommunityContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Community("test", id));

            mockFacade.CommunityRepository = mockCommunityContext.Object;
            mockFacade.ReleasabilityRepository = mockReleasabilityContext.Object;
            var controller = new ReleasabilityController(mockFacade);

            foreach (var model in testViewModels)
            {
                controller.New(model);

                AssertIfCommunityExists(passedObject, model);
            }
        }

        

        /// <summary>
        /// Tests to make sure nations are correctly saved in the model
        /// </summary>
        [TestMethod]
        public void NewActionModelNationsSaving_Test()
        {
            var testViewModels = new[]{
                new ReleasabilityViewModel(){ Name = "EAPC",
                    NationsList = new List<LinkedCheckableListTableViewModel>(){
                        new LinkedCheckableListTableViewModel(){ Id = 1, Label = "United Kingdom", LinkedId = 2 },
                        new LinkedCheckableListTableViewModel(){ Id = 2, Label = "Belgium", LinkedId = 1, Checked = true }
                    }
                },
                new ReleasabilityViewModel(){ Name = "PfP",
                    NationsList = new List<LinkedCheckableListTableViewModel>(){
                        new LinkedCheckableListTableViewModel(){ Id = 1, Label = "United Kingdom", LinkedId = 2, Checked = true },
                        new LinkedCheckableListTableViewModel(){ Id = 2, Label = "Belgium", LinkedId = 1 }
                    }
                }
            };

            var mockReleasabilityContext = new Mock<IReleasabilityRepository>();
            var mockNationContext = new Mock<INationRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var passedObject = new Releasability("TemporaryName"); //Will hold the object passed to repository.Save()

            //When m_repository.Save is called using a Releasability object, run the callback.
            //Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockReleasabilityContext.Setup(repository => repository.Save(It.IsAny<Releasability>()))
                .Callback<Releasability>(passedToMethod => passedObject = passedToMethod);

            mockNationContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Nation("test", id));
            mockFacade.NationRepository = mockNationContext.Object;
            mockFacade.ReleasabilityRepository = mockReleasabilityContext.Object;
            var controller = new ReleasabilityController(mockFacade);
            foreach (var model in testViewModels)
            {
                controller.New(model);

                AssertIfNationExists(passedObject, model);
            }
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void UpdateActionModelSaving_Test()
        {
            var testViewModels = new[]{
                new ReleasabilityViewModel(){
                    Id = 1, Name = "EAPC",
                    CommunitiesList = new List<CheckableListTableViewModel>(){
                        new CheckableListTableViewModel(){ Id = 1, Label = "PfP" },
                        new CheckableListTableViewModel(){ Id = 2, Label = "Full NATO", Checked = true }
                    },
                    NationsList = new List<LinkedCheckableListTableViewModel>(){
                        new LinkedCheckableListTableViewModel(){ Id = 1, Label = "United Kingdom", LinkedId = 2, Checked = true },
                        new LinkedCheckableListTableViewModel(){ Id = 2, Label = "Belgium", LinkedId = 1 }
                    }
                },
                new ReleasabilityViewModel(){
                    Id = 2, Name = "PfP",
                    CommunitiesList = new List<CheckableListTableViewModel>(){
                        new CheckableListTableViewModel(){ Id = 1, Label = "PfP", Checked = true },
                        new CheckableListTableViewModel(){ Id = 2, Label = "Full NATO", Checked = true }
                    },
                    NationsList = new List<LinkedCheckableListTableViewModel>(){
                        new LinkedCheckableListTableViewModel(){ Id = 1, Label = "United Kingdom", LinkedId = 2, Checked = true },
                        new LinkedCheckableListTableViewModel(){ Id = 2, Label = "Belgium", LinkedId = 1, Checked = true }
                    }
                },
            };

            var mockReleasabilityContext = new Mock<IReleasabilityRepository>();
            var mockCommunityContext = new Mock<ICommunityRepository>();
            var mockNationContext = new Mock<INationRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var passedObject = new Releasability("TemporaryName"); //Will hold the object passed to repository.Save()

            //When m_repository.Save is called using a Releasability object, run the callback.
            //Callback captures paramater passed to m_repository.Save and stores it in local variable.
            mockReleasabilityContext.Setup(repository => repository.Save(It.IsAny<Releasability>()))
                .Callback<Releasability>(passedToMethod => passedObject = passedToMethod);

            //Mock a object on repository Get() calls
            mockReleasabilityContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Releasability("test", id));
            mockCommunityContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Community("test", id));
            mockNationContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Nation("test", id));
            mockFacade.NationRepository = mockNationContext.Object;
            mockFacade.ReleasabilityRepository = mockReleasabilityContext.Object;
            mockFacade.CommunityRepository = mockCommunityContext.Object;
            var controller = new ReleasabilityController(mockFacade);
            foreach (var model in testViewModels)
            {
                controller.Update(model);

                Assert.AreEqual(model.Id, passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);

                AssertIfCommunityExists(passedObject, model);
                AssertIfNationExists(passedObject, model);
            }
        }

        /// <summary>
        /// Asserts if a community exists or doesn't exist in a passed object, depending on whether or not it was checked in the model
        /// </summary>
        /// <param name="passedObject">The object to be checked</param>
        /// <param name="model">The model used to determine if the community was selected or not</param>
        private static void AssertIfCommunityExists(Releasability passedObject, ReleasabilityViewModel model)
        {
            foreach (var community in model.CommunitiesList)
            {
                var exists = false;

                foreach (var passedCommunity in passedObject.Communities)
                {
                    if (passedCommunity.Id == community.Id)
                    {
                        exists = true;
                    }
                }

                if (community.Checked)
                {
                    Assert.IsTrue(exists);
                }
                else
                {
                    Assert.IsFalse(exists);
                }
            }
        }

        /// <summary>
        /// Asserts if a nation exists or doesn't exist in a passed object, depending on whether or not it was checked in the model
        /// </summary>
        /// <param name="passedObject">The object to be checked</param>
        /// <param name="model">The model used to determine if the nation was selected or not</param>
        private static void AssertIfNationExists(Releasability passedObject, ReleasabilityViewModel model)
        {
            foreach (var nation in model.NationsList)
            {
                var exists = false;

                foreach (var passedNation in passedObject.Nations)
                {
                    if (passedNation.Id == nation.Id)
                    {
                        exists = true;
                    }
                }

                if (nation.Checked)
                {
                    Assert.IsTrue(exists);
                }
                else
                {
                    Assert.IsFalse(exists);
                }
            }
        }
    }
}
