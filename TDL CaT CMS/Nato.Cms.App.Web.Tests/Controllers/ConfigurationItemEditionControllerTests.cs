using System;
using System.Net;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    [TestClass]
    public class ConfigurationItemEditionControllerTests
    {
        /// <summary>
        /// Gets or sets the sample document owner unit tests can utilise
        /// </summary>
        private Nation m_SampleDocumentOwner { get; set; }

        /// <summary>
        /// Gets or sets the sample custodian unit tests can utilise
        /// </summary>
        private User m_SampleCustodian { get; set; }

        /// <summary>
        /// Sample configuration item tests can utilise
        /// </summary>
        private ConfigurationItem m_SampleConfigurationItem { get; set; }

        private Mock<UnitOfWork> mockUnitOfWork { get; set; }

        /// <summary>
        /// Number of times the save method of the ci edition repository has been called
        /// </summary>
        private int m_CiEditionRepositorySaveCallCount { get; set; }

        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IConfigurationItemEditionService> _configurationItemEditionService;

        private Mock<IChangeProposalService> _changeProposalService;


        /// <summary>
        /// Initilises the sample data for
        /// </summary>
        [TestInitialize]
        public void Initalise()
        {
            m_SampleDocumentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            m_SampleCustodian = new User()
            {
                FirstName = "John",
                LastName = "Smith",
                Nationality = m_SampleDocumentOwner
            };
            m_SampleConfigurationItem = new ConfigurationItem(1, "STANAG 5516", "5516", m_SampleDocumentOwner, m_SampleCustodian);
            mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            PopulateSampleConfigurationItemRepository();
            PopulateSampleConfigurationItemEditionRepository();
            _configurationItemEditionService = new Mock<IConfigurationItemEditionService>();
            _changeProposalService = new Mock<IChangeProposalService>();
        }

        /// <summary>
        /// Ensure the view is returned with a model appropriate for creating a new nation
        /// </summary>
        [TestMethod]
        public void NewActionViewEmptyModel_Test()
        {
            // Arrange
            var controller = new ConfigurationItemEditionController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                _configurationItemEditionService.Object,
                _changeProposalService.Object);

            // act
            var view = controller.New(1) as ViewResult;

            // assert
            var model = view.Model as ConfigurationItemEditionViewModel;
            var isEmpty = model.Id == default(int) && model.Name == default(string) &&
                          model.ConfigurationItemId == m_SampleConfigurationItem.Id;
            Assert.IsTrue(isEmpty);
        }

        /// <summary>
        /// Ensure that the new ci edition view model is saved to the repository
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {
            var viewModel = new ConfigurationItemEditionViewModel()
            {
                Name = "STANAG 5516",
                ConfigurationItemId = m_SampleConfigurationItem.Id
            };
            var controller = new ConfigurationItemEditionController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                _configurationItemEditionService.Object,
                _changeProposalService.Object);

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
            var controller = new ConfigurationItemEditionController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                _configurationItemEditionService.Object,
                _changeProposalService.Object);
            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);
            Assert.AreEqual(0, m_CiEditionRepositorySaveCallCount);
        }

        /// <summary>
        /// Test to ensure if a ci Edition does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingCiEditionNotExistRequest()
        {
            var mockCiEditionRepo = new Mock<GenericRepository<ConfigurationItemEdition>>();
            mockCiEditionRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();
            mockUnitOfWork.RegisterMockRepository(mockCiEditionRepo.Object);
            var controller = new ConfigurationItemEditionController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                _configurationItemEditionService.Object,
                _changeProposalService.Object);
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a nation with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateConfigurationItemEdition_Test()
        {
            var viewModel = new ConfigurationItemEditionViewModel()
            {
                Name = "Edition 1",
                ConfigurationItemId = m_SampleConfigurationItem.Id
            };
            var controller = new ConfigurationItemEditionController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                _configurationItemEditionService.Object,
                _changeProposalService.Object);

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
            var controller = new ConfigurationItemEditionController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                _configurationItemEditionService.Object,
                _changeProposalService.Object);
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
            var mockCIEditionRepo = new Mock<GenericRepository<ConfigurationItemEdition>>();

            mockCIEditionRepo.Setup(r => r.Save(It.IsAny<ConfigurationItemEdition>())).Throws<Exception>();
            mockUnitOfWork.RegisterMockRepository(mockCIEditionRepo.Object);
            var viewModel = new ConfigurationItemEditionViewModel()
            {
                Id = 1,
                ConfigurationItemId = 1,
                Name = "Edition 3"
            };
            var controller = new ConfigurationItemEditionController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                _configurationItemEditionService.Object,
                _changeProposalService.Object);

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);
        }

        /// <summary>
        /// Populates the ci edition repository property
        /// </summary>
        private void PopulateSampleConfigurationItemEditionRepository()
        {
            m_CiEditionRepositorySaveCallCount = 0;
            var mockCiEditionRepo = new Mock<GenericRepository<ConfigurationItemEdition>>();

            mockCiEditionRepo.Setup(repo => repo.Save(It.IsAny<ConfigurationItemEdition>()))
                .Callback<ConfigurationItemEdition>(
                    n => m_CiEditionRepositorySaveCallCount++);

            mockUnitOfWork.RegisterMockRepository(mockCiEditionRepo.Object);
        }

        /// <summary>
        /// Populates the sample configuration item repository property
        /// </summary>
        private void PopulateSampleConfigurationItemRepository()
        {
            var sampleConfigurationItemRepository = new Mock<GenericRepository<ConfigurationItem>>();
            sampleConfigurationItemRepository.Setup(r => r.Get(m_SampleConfigurationItem.Id))
                .Returns(m_SampleConfigurationItem);

            mockUnitOfWork.RegisterMockRepository(sampleConfigurationItemRepository.Object);
        }
    }
}
