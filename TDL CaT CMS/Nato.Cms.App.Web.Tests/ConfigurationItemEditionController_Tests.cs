using System;
using System.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.Mvc;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using System.Collections.Generic;
using Nato.Cms.Data.Repositories;
using Moq;
using Nato.Cms.Models.Domain;
using System.Linq;
using Nato.Cms.Data;
using System.Net;

namespace Nato.Cms.App.Web.Tests
{
    [TestClass]
    public class ConfigurationItemEditionController_Tests
    {
      

        /// <summary>
        /// Ensure the view is returned with a model appropriate for creating a new nation 
        /// </summary>
        [TestMethod]
        public void NewActionViewEmptyModel_Test()
        {
            var custodian = new Nation("United Kingdom", 1) {Abbreviation = "GBR", ShortAbbreviation = "GB"};
            var ci = new ConfigurationItem(1, "STANAG 5516", "5516",custodian );

            var mockCiRepo = new Mock<IConfigurationItemRepository>();
            mockCiRepo.Setup(r => r.Get(ci.Id))
                .Returns(ci);
            
            
            var controller = new ConfigurationItemEditionController(null, mockCiRepo.Object);
            var view = controller.New(1) as ViewResult;
            var model = view.Model as ConfigurationItemEditionViewModel;
            var isEmpty = model.Id == default(int) && model.Name == default(string) && model.ConfigurationItemId == ci.Id;
            Assert.IsTrue(isEmpty);
        }

        /// <summary>
        /// Builds a mock community repository for use in tests
        /// </summary>
        /// <returns></returns>
        private static Mock<ICommunityRepository> BuildMockCommunityRepository()
        {
            var mockCommunityRepo = new Mock<ICommunityRepository>();
            mockCommunityRepo.Setup(m => m.Get()).Returns
                (
                    new List<Community>()
                    {
                        new Community("NATO"),
                        new Community("EAPC"),
                        new Community("PfP")
                    }
                );
            return mockCommunityRepo;
        }

        /// <summary>
        /// Ensure that the new nation view model is saved to the repository 
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {

            var callCount = 0;

            var mockCiEditionRepo = new Mock<IConfigurationItemEditionRepository>();

            mockCiEditionRepo.Setup(repo => repo.Save(It.IsAny<ConfigurationItemEdition>())).Callback<ConfigurationItemEdition>
                (n => callCount++);

            var custodian = new Nation("United Kingdom", 1) {Abbreviation = "GBR", ShortAbbreviation = "GB"};
            var ci = new ConfigurationItem("STANAG 5516", "5516", custodian);

            var mockCiRepo = new Mock<IConfigurationItemRepository>();
            mockCiRepo.Setup(r => r.Get(ci.Id))
                .Returns(ci);

            var viewModel = new ConfigurationItemEditionViewModel() {Name = "STANAG 5516",ConfigurationItemId = ci.Id};
            var controller = new ConfigurationItemEditionController(mockCiEditionRepo.Object,mockCiRepo.Object);

            var returnedAction = controller.New(viewModel);

            Assert.AreEqual(1, callCount);
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {

            var saveCallCount = 0;
            var mockCiEditionRepo = new Mock<IConfigurationItemEditionRepository>();

            mockCiEditionRepo.Setup(r => r.Save(It.IsAny<ConfigurationItemEdition>()))
                .Callback<ConfigurationItemEdition>(e => saveCallCount++);

            var viewModel = new ConfigurationItemEditionViewModel() { };
            var controller = new ConfigurationItemEditionController(mockCiEditionRepo.Object, null);
            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);
            Assert.AreEqual(0, saveCallCount);


        }

        /// <summary>
        /// Ensure that index action returns a view with appropriate data
        /// </summary>
        [TestMethod]
        public void IndexAction_Test()
        {
            var mockCiEditionRepo = new Mock<IConfigurationItemEditionRepository>();

            var custodian = new Nation("United Kingdom",1){Abbreviation="GBR",ShortAbbreviation="GB"};


            var tdlCaT = new Group(1,"TDL CaT");

            var ci = new ConfigurationItem(1, "STANAG 5516", "5516", custodian);
            ci.SetGroup(tdlCaT);


            ci.AddEdition(new ConfigurationItemEdition("Edition One"));
            ci.AddEdition(new ConfigurationItemEdition("Edition Two"));
            ci.AddEdition(new ConfigurationItemEdition("Edition Three"));
            ci.AddEdition(new ConfigurationItemEdition("Edition Four"));
            ci.AddEdition(new ConfigurationItemEdition("Edition Five"));
            ci.AddEdition(new ConfigurationItemEdition("Edition Six"));
            ci.AddEdition(new ConfigurationItemEdition("Edition Seven"));

            var mockCiRepo = new Mock<IConfigurationItemRepository>();
            mockCiRepo.Setup(r => r.Get(ci.Id))
                .Returns(ci);

          

            var controller = new ConfigurationItemEditionController(null, mockCiRepo.Object);
            var view = controller.Index(1) as ViewResult;
            var model = view.Model as ConfigurationItemViewModel;

            Assert.AreEqual(7, model.Editions.Count());
        }

        /// <summary>
        /// Test to ensure if a nation does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingCiEditionNotExistRequest()
        {

            var mockCiEditionRepo = new Mock<IConfigurationItemEditionRepository>();
            mockCiEditionRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();

            var controller = new ConfigurationItemEditionController(mockCiEditionRepo.Object, null);
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a nation with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateConfigurationItemEdition_Test()
        {
            var mockCiEditionRepo = new Mock<IConfigurationItemEditionRepository>();
            var saveCallCount = 0;

            var custodian = new Nation("United Kingdom", 1){Abbreviation = "GBR",ShortAbbreviation = "GB"};

            var ci = new ConfigurationItem(1, "STANAG 5516", "5516",custodian );

            var mockCiRepo = new Mock<IConfigurationItemRepository>();
            mockCiRepo.Setup(r => r.Get(ci.Id))
                .Returns(ci);

            mockCiEditionRepo.Setup(r => r.Save(It.IsAny<ConfigurationItemEdition>()))
                .Callback<ConfigurationItemEdition>(n => saveCallCount++);

            var viewModel = new ConfigurationItemEditionViewModel() {Name="Edition 1",ConfigurationItemId=ci.Id};
            var controller = new ConfigurationItemEditionController(mockCiEditionRepo.Object,mockCiRepo.Object);

            var result = controller.Update(viewModel) as RedirectToRouteResult;

            Assert.AreEqual(1, saveCallCount);
            Assert.IsNotNull(result);

        }

        /// <summary>
        /// Ensures that the controller handles models that fail validation correctly
        /// </summary>
        [TestMethod]
        public void UpdateCIModelFailsValidation_Test()
        {
            var mockCiEditionRepo = new Mock<IConfigurationItemEditionRepository>();
            var saveCallCount = 0;
            mockCiEditionRepo
                .Setup(r => r.Save(It.IsAny<ConfigurationItemEdition>()))
                .Callback<ConfigurationItemEdition>(n => saveCallCount++);

            var viewModel = new ConfigurationItemEditionViewModel();
            var controller = new ConfigurationItemEditionController(mockCiEditionRepo.Object, null);
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(0, saveCallCount);
            Assert.AreEqual(actionResult.Model, viewModel);

        }

        /// <summary>
        /// Ensure that when the controller handles an unexcepted exception gracefully
        /// </summary>
        [TestMethod]
        public void UpdateCIExceptionThrown_Test()
        {
            var mockCIEditionRepo = new Mock<IConfigurationItemEditionRepository>();

            mockCIEditionRepo
                .Setup(r => r.Save(It.IsAny<ConfigurationItemEdition>()))
                .Throws<Exception>();


            var viewModel = new ConfigurationItemEditionViewModel() { };
            var controller = new ConfigurationItemEditionController(mockCIEditionRepo.Object,null);

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);


        }
    }
}
