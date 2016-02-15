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
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the <see cref="NationController"/> 
    /// </summary>
    [TestClass]
    public class NationController_Tests
    {
        /// <summary>
        /// Number of times the save method of the sample nation repository has been called
        /// </summary>
        private int m_SampleNationRepositoryCallCount { get; set; }

        private Mock<UnitOfWork> mockRepositoryFacade { get; set; }

        /// <summary>
        /// Initialises sample data for each test
        /// </summary>
        [TestInitialize]
        public void InitialiseTests()
        {
            mockRepositoryFacade = UnitOfWorkMocker.MockUnitOfWork();
            mockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockCommunitySetup().Object);
            PrepareSampleNationRepository();
        }

        /// <summary>
        /// Prepares the sample nation repository for use in a test
        /// </summary>
        private void PrepareSampleNationRepository()
        {
            m_SampleNationRepositoryCallCount = 0;
            var mockNationRepo = new Mock<GenericRepository<Nation>>();
            mockNationRepo.Setup(repo => repo.Save(It.IsAny<Nation>())).Callback<Nation>
                (n => m_SampleNationRepositoryCallCount++);
            mockRepositoryFacade.RegisterMockRepository(mockNationRepo.Object);
        }

        /// <summary>
        /// Prepares the sample community repository for use in a tests
        /// </summary>
        private void PrepareSampleCommunityRepository()
        {
            // var mockCommunityRepo = new Mock<ICommunityRepository>();
            // mockCommunityRepo.Setup(m => m.Get(false)).Returns
            // (
            // new List<Community>()
            // {
            // new Community("NATO"),
            // new Community("EAPC"),
            // new Community("PfP")
            // }
            // );
            // mockRepositoryFacade.CommunityRepository = mockCommunityRepo.Object;
        }

        /// <summary>
        /// Ensure calling New action of controller returns the New view
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewView_Test()
        {
            // TODO: Remove this test as can only check the name of the view if the overload where name is specified is used
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var view = controller.New() as ViewResult;

            Assert.IsNotNull(view);
            Assert.AreEqual("New", view.ViewName);
        }

        /// <summary>
        /// Ensure the view is returned with a model appropriate for creating a new nation 
        /// </summary>
        [TestMethod]
        public void NewActionViewEmptyModel_Test()
        {
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var view = controller.New() as ViewResult;

            Assert.IsNotNull(view);
            var model = view.Model as NationViewModel;

            Assert.IsNotNull(model);
            var isEmpty = model.Id == default(int) && model.Name == default(string) &&
                          model.Abbreviation == default(string) && model.ShortAbbreviation == default(string);

            Assert.AreEqual(3, model.Communities.Count());
            Assert.IsTrue(isEmpty);
        }

        /// <summary>
        /// Ensure that the new nation view model is saved to the repository 
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {
            var viewModel = new NationViewModel()
            {
                Abbreviation = "GBR", 
                ShortAbbreviation = "UK", 
                CommunityId = 2, 
                Name = "United Kingdom"
            };
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());

            var returnedAction = controller.New(viewModel);

            Assert.AreEqual(1, m_SampleNationRepositoryCallCount);
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {
            var viewModel = new NationViewModel();
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);
            Assert.AreEqual(0, m_SampleNationRepositoryCallCount);
        }

        /// <summary>
        /// Ensure that index action returns a view with appropriate data
        /// </summary>
        [TestMethod]
        public void IndexAction_Test()
        {
            var mockNationRepo = new Mock<GenericRepository<Nation>>();

            var nato = new Community("North Atlantic Treaty Organisation", "NATO");

            mockNationRepo.Setup(m => m.Get(true)).Returns
                (
                    new List<Nation>()
                    {
                        new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US", Community = nato }, 
                        new Nation("United Kingdom")
                        {
                            Abbreviation = "GBR", 
                            ShortAbbreviation = "UK", 
                            Community = nato
                        }, 
                        new Nation("Germany") { Abbreviation = "DEU", ShortAbbreviation = "DE", Community = nato }, 
                        new Nation("France") { Abbreviation = "FRA", ShortAbbreviation = "FR", Community = nato }, 
                        new Nation("Belgium") { Abbreviation = "BEL", ShortAbbreviation = "BE", Community = nato }, 
                        new Nation("Spain") { Abbreviation = "ESP", ShortAbbreviation = "ES", Community = nato }, 
                        new Nation("Italy") { Abbreviation = "ITA", ShortAbbreviation = "IT", Community = nato }
                    }
                );
            mockRepositoryFacade.RegisterMockRepository(mockNationRepo.Object);
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var view = controller.Index() as ViewResult;

            Assert.IsNotNull(view);
            var model = view.Model as IEnumerable<NationViewModel>;
            Assert.IsNotNull(model);
            Assert.AreEqual(7, model.Count());
        }

        /// <summary>
        /// Test to ensure if a nation does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingNationNotExistRequest()
        {
            var mockNationRepo = new Mock<GenericRepository<Nation>>();
            mockNationRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();
            mockRepositoryFacade.RegisterMockRepository(mockNationRepo.Object);
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;

            Assert.IsNotNull(httpStatusErrorResult);
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a nation with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateNation_Test()
        {
            var viewModel = new NationViewModel()
            {
                Id = 1, 
                Name = "United Kingdom", 
                Abbreviation = "GBR", 
                ShortAbbreviation = "GB"
            };
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());

            var result = controller.Update(viewModel) as RedirectToRouteResult;

            Assert.AreEqual(1, m_SampleNationRepositoryCallCount);
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Ensures that the controller handles models that fail validation correctly
        /// </summary>
        [TestMethod]
        public void UpdateNationModelFailsValidation_Test()
        {
            var viewModel = new NationViewModel();
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(0, m_SampleNationRepositoryCallCount);
            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);
        }

        /// <summary>
        /// Ensure that when the controller handles an unexcepted exception gracefully
        /// </summary>
        [TestMethod]
        public void UpdateNationExceptionThrown_Test()
        {
            var mockNationRepo = new Mock<GenericRepository<Nation>>();

            mockNationRepo.Setup(r => r.Save(It.IsAny<Nation>()))
                .Throws<Exception>();
            mockRepositoryFacade.RegisterMockRepository(mockNationRepo.Object);
            var viewModel = new NationViewModel() { Name = "Test", Abbreviation = "TES", ShortAbbreviation = "TE" };
            var controller = new NationController(
                MockObject.Get<ILogger>(), 
                mockRepositoryFacade.Object, 
                MockObject.Get<IMembershipService>(), 
                MockObject.Get<IProfileService>());

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);
        }
    }
}
