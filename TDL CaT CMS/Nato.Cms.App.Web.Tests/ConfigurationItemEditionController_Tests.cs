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
        /// Sample custodian unit tests can utilise
        /// </summary>
        private Nation m_SampleCustodian { get; set; }

        /// <summary>
        /// Sample configuration item tests can utilise
        /// </summary>
        private ConfigurationItem m_SampleConfigurationItem { get; set; }

        /// <summary>
        /// Sample configuration item repository tests can utilise
        /// </summary>
        private IConfigurationItemRepository m_sampleConfigurationItemRepository { get; set; }

        /// <summary>
        /// Sample CI edition repository tests can utilise
        /// </summary>
        private IConfigurationItemEditionRepository m_sampleConfigurationItemEditionRepository { get; set; }

        /// <summary>
        /// Number of times the save method of the ci edition repository has been called
        /// </summary>
        private int m_CiEditionRepositorySaveCallCount { get; set; }
    
        /// <summary>
        /// Initilises the sample data for 
        /// </summary>
        [TestInitialize]
        public void Initalise()
        {
            m_SampleCustodian = new Nation("United Kingdom", 1) { Abbreviation = "GBR", ShortAbbreviation = "GB" };
            m_SampleConfigurationItem = new ConfigurationItem(1, "STANAG 5516", "5516", m_SampleCustodian);

            PopulateSampleConfigurationItemRepository();
            PopulateSampleConfigurationItemEditionRepository();
        }

        /// <summary>
        /// Populates the ci edition repository property
        /// </summary>
        private void PopulateSampleConfigurationItemEditionRepository()
        {
            m_CiEditionRepositorySaveCallCount = 0;
            var mockCiEditionRepo = new Mock<IConfigurationItemEditionRepository>();

            mockCiEditionRepo.Setup(repo => repo.Save(It.IsAny<ConfigurationItemEdition>())).Callback<ConfigurationItemEdition>
                (n => m_CiEditionRepositorySaveCallCount++);

            m_sampleConfigurationItemEditionRepository = mockCiEditionRepo.Object;
        }

        /// <summary>
        /// Populates the sample configuration item repository property
        /// </summary>
        private void PopulateSampleConfigurationItemRepository()
        {
            var sampleConfigurationItemRepository = new Mock<IConfigurationItemRepository>();
            sampleConfigurationItemRepository.Setup(r => r.Get(m_SampleConfigurationItem.Id))
                .Returns(m_SampleConfigurationItem);

            m_sampleConfigurationItemRepository = sampleConfigurationItemRepository.Object;
        }

        /// <summary>
        /// Ensure the view is returned with a model appropriate for creating a new nation 
        /// </summary>
        [TestMethod]
        public void NewActionViewEmptyModel_Test()
        {
            //Arrange                        
            var controller = new ConfigurationItemEditionController(null, m_sampleConfigurationItemRepository);
            
            //act
            var view = controller.New(1) as ViewResult;
            
            //assert
            var model = view.Model as ConfigurationItemEditionViewModel;
            var isEmpty = model.Id == default(int) && model.Name == default(string) && model.ConfigurationItemId == m_SampleConfigurationItem.Id;
            Assert.IsTrue(isEmpty);
        }

       
        /// <summary>
        /// Ensure that the new ci edition view model is saved to the repository 
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {
            var viewModel = new ConfigurationItemEditionViewModel() {Name = "STANAG 5516",ConfigurationItemId = m_SampleConfigurationItem.Id};
            var controller = new ConfigurationItemEditionController(m_sampleConfigurationItemEditionRepository,m_sampleConfigurationItemRepository);

            var returnedAction = controller.New(viewModel);

            Assert.AreEqual(1, m_CiEditionRepositorySaveCallCount);
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {
            var viewModel = new ConfigurationItemEditionViewModel() { };
            var controller = new ConfigurationItemEditionController(m_sampleConfigurationItemEditionRepository, null);
            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);
            Assert.AreEqual(0, m_CiEditionRepositorySaveCallCount);


        }

        /// <summary>
        /// Ensure that index action returns a view with appropriate data
        /// </summary>
        [TestMethod]
        public void IndexAction_Test()
        {           
            var tdlCaT = new Group(1,"TDL CaT");
            m_SampleConfigurationItem.SetGroup(tdlCaT);
            m_SampleConfigurationItem.AddEdition(new ConfigurationItemEdition("Edition One"));
            m_SampleConfigurationItem.AddEdition(new ConfigurationItemEdition("Edition Two"));
            m_SampleConfigurationItem.AddEdition(new ConfigurationItemEdition("Edition Three"));
            m_SampleConfigurationItem.AddEdition(new ConfigurationItemEdition("Edition Four"));
            m_SampleConfigurationItem.AddEdition(new ConfigurationItemEdition("Edition Five"));
            m_SampleConfigurationItem.AddEdition(new ConfigurationItemEdition("Edition Six"));
            m_SampleConfigurationItem.AddEdition(new ConfigurationItemEdition("Edition Seven"));

            var controller = new ConfigurationItemEditionController(null, m_sampleConfigurationItemRepository);
            var view = controller.Index(1) as ViewResult;
            var model = view.Model as ConfigurationItemViewModel;

            Assert.AreEqual(7, model.Editions.Count());
        }

        /// <summary>
        /// Test to ensure if a ci Edition does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingCiEditionNotExistRequest()
        {

            var mockCiEditionRepo = new Mock<IConfigurationItemEditionRepository>();
            mockCiEditionRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();

            var controller = new ConfigurationItemEditionController(mockCiEditionRepo.Object, null);
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a nation with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateConfigurationItemEdition_Test()
        {
            var viewModel = new ConfigurationItemEditionViewModel() {Name="Edition 1",ConfigurationItemId=m_SampleConfigurationItem.Id};
            var controller = new ConfigurationItemEditionController(m_sampleConfigurationItemEditionRepository,m_sampleConfigurationItemRepository);

            var result = controller.Update(viewModel) as RedirectToRouteResult;

            Assert.AreEqual(1, m_CiEditionRepositorySaveCallCount);
            Assert.IsNotNull(result);

        }

        /// <summary>
        /// Ensures that the controller handles models that fail validation correctly
        /// </summary>
        [TestMethod]
        public void UpdateCIModelFailsValidation_Test()
        {
            var viewModel = new ConfigurationItemEditionViewModel();
            var controller = new ConfigurationItemEditionController(m_sampleConfigurationItemEditionRepository, null);
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(0, m_CiEditionRepositorySaveCallCount);
            Assert.AreEqual(actionResult.Model, viewModel);

        }

        /// <summary>
        /// Ensure that when the controller handles an unexcepted exception gracefully
        /// </summary>
        [TestMethod]
        public void UpdateCiEditionExceptionThrown_Test()
        {
            var mockCIEditionRepo = new Mock<IConfigurationItemEditionRepository>();

            mockCIEditionRepo
                .Setup(r => r.Save(It.IsAny<ConfigurationItemEdition>()))
                .Throws<Exception>();

            var viewModel = new ConfigurationItemEditionViewModel() {Id = 1,ConfigurationItemId = 1,Name = "Edition 3"};
            var controller = new ConfigurationItemEditionController(mockCIEditionRepo.Object,null);

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);


        }
    }
}
