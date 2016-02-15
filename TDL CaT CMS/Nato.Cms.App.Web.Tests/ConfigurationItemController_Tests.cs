using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="ConfigurationItemController"/>
    /// </summary>
    [TestClass]
    public class ConfigurationItemController_Tests
    {
        /// <summary>
        /// Number of times the save method of the sample nation repository has been called
        /// </summary>
        private int m_SampleConfiugrationItemRepositoryCallCount { get; set; }

        /// <summary>
        /// Sample group for use in unit tests
        /// </summary>
        private CapabilityTeam m_SampleGroup { get; set; }

        /// <summary>
        /// Sample nation for use in tests
        /// </summary>
        private Nation m_SampleCustodian { get; set; }

        private Mock<UnitOfWork> unitOfWorkMock { get; set; }

        /// <summary>
        /// Initialises sample data for each test
        /// </summary>
        [TestInitialize]
        public void InitialiseTests()
        {
            m_SampleGroup = UnitOfWorkMocker.MockGroupSetup().Object.Get(1);
            m_SampleCustodian = UnitOfWorkMocker.MockNationSetup().Object.Get(1);
            unitOfWorkMock = UnitOfWorkMocker.MockUnitOfWork();
            PrepareSampleConfigurationItemRepository();
            PrepareSampleNationRepository();
            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object);
        }

        /// <summary>
        /// Prepares the sample nations repository for use
        /// </summary>
        private void PrepareSampleNationRepository()
        {
            var nations = new List<Nation>()
            {
                new Nation("United States", 0) { Abbreviation = "USA", ShortAbbreviation = "US" }, 
                new Nation("United Kingdom", 1) { Abbreviation = "GBR", ShortAbbreviation = "GB" }, 
                new Nation("France", 2) { Abbreviation = "FRA", ShortAbbreviation = "FR" }
            };

            var mockNationRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<DocumentOwner>, DocumentOwner>
                    (nations);
            mockNationRepo.Setup(r => r.Get(false))
                .Returns
                (
                    nations
                );

            
            unitOfWorkMock.RegisterMockRepository(mockNationRepo.Object);
        }

        /// <summary>
        /// Prepares the sample nation repository for use in a test
        /// </summary>
        private void PrepareSampleConfigurationItemRepository()
        {
            m_SampleConfiugrationItemRepositoryCallCount = 0;

            var mockConfigurationItemEdition = UnitOfWorkMocker.MockConfigItemSetup();
            mockConfigurationItemEdition.Setup(repo => repo.Save(It.IsAny<ConfigurationItem>()))
                .Callback<ConfigurationItem>
                (n => m_SampleConfiugrationItemRepositoryCallCount++);

            unitOfWorkMock.RegisterMockRepository(mockConfigurationItemEdition.Object);
        }

        /// <summary>
        /// Ensure calling New action of controller returns the New view
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewView_Test()
        {
            // TODO: Remove this test as can only check the name of the view if the overload where name is specified is used
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var view = controller.New(1) as ViewResult;

            Assert.IsNotNull(view);
            Assert.AreEqual("New", view.ViewName);
            Assert.AreEqual(3, ((IEnumerable<DocumentOwner>)controller.ViewBag.Custodians).Count());
        }

        /// <summary>
        /// Ensure the view is returned with a model appropriate for creating a new nation 
        /// </summary>
        [TestMethod]
        public void NewActionViewEmptyModel_Test()
        {
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var view = controller.New(m_SampleGroup.Id) as ViewResult;

            Assert.IsNotNull(view);
            var model = view.Model as ConfigurationItemViewModel;

            Assert.IsNotNull(model);
            var isEmpty = model.Id == default(int) && model.Name == default(string) &&
                          model.Abbreviation == default(string) && model.GroupId == m_SampleGroup.Id &&
                          model.CustodianId == default(int);

            Assert.IsTrue(isEmpty);
        }

        /// <summary>
        /// Ensure that the new nation view model is saved to the repository 
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {
            var viewModel = new ConfigurationItemViewModel
            {
                Abbreviation = "5516", 
                CustodianId = m_SampleCustodian.Id, 
                GroupId = m_SampleGroup.Id, 
                Name = "STANAG 5516"
            };
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());

            var returnedAction = controller.New(viewModel);

            Assert.AreEqual(1, m_SampleConfiugrationItemRepositoryCallCount);
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {
            var viewModel = new ConfigurationItemViewModel();
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);
            Assert.AreEqual(0, m_SampleConfiugrationItemRepositoryCallCount);
        }

        /// <summary>
        /// Ensure that index action returns a view with appropriate data
        /// </summary>
        [TestMethod]
        public void IndexAction_Test()
        {
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var view = controller.Index(m_SampleGroup.Id) as ViewResult;

            Assert.AreEqual(m_SampleGroup.Id, (int)controller.ViewBag.GroupId);
            Assert.AreEqual(m_SampleGroup.Name, (string)controller.ViewBag.GroupName);
        }

        /// <summary>
        /// Test to ensure if a nation does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingConfigurationItemNotExistRequest()
        {
            var mockConfigurationItemRepository = new Mock<GenericRepository<ConfigurationItem>>();
            mockConfigurationItemRepository.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();
            unitOfWorkMock.RegisterMockRepository(mockConfigurationItemRepository.Object);
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var httpStatusErrorResult = controller.Update(m_SampleGroup.Id) as HttpStatusCodeResult;

            Assert.IsNotNull(httpStatusErrorResult);
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a nation with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateConfigurationItem_Test()
        {
            var viewModel = new ConfigurationItemViewModel()
            {
                Abbreviation = "5516", 
                CustodianId = m_SampleCustodian.Id, 
                GroupId = m_SampleGroup.Id, 
                Name = "STANAG 5516"
            };
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());

            var result = controller.Update(viewModel) as RedirectToRouteResult;

            Assert.AreEqual(1, m_SampleConfiugrationItemRepositoryCallCount);
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Ensures that the controller handles models that fail validation correctly
        /// </summary>
        [TestMethod]
        public void UpdateConfigurationItemModelFailsValidation_Test()
        {
            var viewModel = new ConfigurationItemViewModel();
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(0, m_SampleConfiugrationItemRepositoryCallCount);
            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);
        }

        /// <summary>
        /// Ensure that when the controller handles an unexcepted exception gracefully
        /// </summary>
        [TestMethod]
        public void UpdateConfigurationItemExceptionThrown_Test()
        {
            var mockConfigurationItemRepository = new Mock<GenericRepository<ConfigurationItem>>();

            mockConfigurationItemRepository.Setup(r => r.Save(It.IsAny<ConfigurationItem>()))
                .Throws<Exception>();
            unitOfWorkMock.RegisterMockRepository(mockConfigurationItemRepository.Object);
            var viewModel = new ConfigurationItemViewModel()
            {
                Abbreviation = "5516", 
                CustodianId = m_SampleCustodian.Id, 
                GroupId = m_SampleGroup.Id, 
                Name = "STANAG 5516"
            };
            var controller = new ConfigurationItemController(
                MockObject.Get<ILogger>(), 
                unitOfWorkMock.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);
        }
    }
}
