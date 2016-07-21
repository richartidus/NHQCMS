using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Tests for the <see cref="NationController"/>
    /// </summary>
    [TestClass]
    public class NationControllerTests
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
            var nations = new List<Nation>()
            {
                NationModels.GetValidNation()
            };
            var mockNationRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(nations);
            m_SampleNationRepositoryCallCount = 0;
            mockNationRepo.Setup(repo => repo.Save(It.IsAny<Nation>())).Callback<Nation>(
                n => m_SampleNationRepositoryCallCount++);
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
            var controller = NewNationController(mockRepositoryFacade.Object);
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
            var controller = NewNationController(mockRepositoryFacade.Object);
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
                Name = "United Kingdom",
                Communities = new List<CheckableListTableViewModel>()
                {
                    new CheckableListTableViewModel()
                    {
                        Checked = true,
                        Id = 1
                    }
                }
            };
            var controller = NewNationController(mockRepositoryFacade.Object);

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
            var viewModel = new NationViewModel()
            {
                Communities = new List<CheckableListTableViewModel>()
                {
                    new CheckableListTableViewModel()
                    {
                        Checked = true
                    }
                }
            };
            var controller = NewNationController(mockRepositoryFacade.Object);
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
            var communities = new List<Community>()
            {
                nato
            };

            mockNationRepo.Setup(m => m.Get(true)).Returns(
                    new List<Nation>()
                    {
                        new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US", Communities = communities },
                        new Nation("United Kingdom") { Abbreviation = "GBR", ShortAbbreviation = "UK", Communities = communities },
                        new Nation("Germany") { Abbreviation = "DEU", ShortAbbreviation = "DE", Communities = communities },
                        new Nation("France") { Abbreviation = "FRA", ShortAbbreviation = "FR", Communities = communities },
                        new Nation("Belgium") { Abbreviation = "BEL", ShortAbbreviation = "BE", Communities = communities },
                        new Nation("Spain") { Abbreviation = "ESP", ShortAbbreviation = "ES", Communities = communities },
                        new Nation("Italy") { Abbreviation = "ITA", ShortAbbreviation = "IT", Communities = communities }
                    });
            mockRepositoryFacade.RegisterMockRepository(mockNationRepo.Object);
            var controller = NewNationController(mockRepositoryFacade.Object);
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
            var controller = NewNationController(mockRepositoryFacade.Object);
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
                ShortAbbreviation = "GB",
                Communities = new List<CheckableListTableViewModel>()
                {
                    new CheckableListTableViewModel()
                    {
                        Checked = true,
                        Id = 1
                    }
                }
            };
            var controller = NewNationController(mockRepositoryFacade.Object);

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
            var viewModel = new NationViewModel()
            {
                Communities = new List<CheckableListTableViewModel>()
                {
                    new CheckableListTableViewModel()
                    {
                        Checked = true
                    }
                }
            };
            var controller = NewNationController(mockRepositoryFacade.Object);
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
            var viewModel = new NationViewModel() {
                Name = "Test",
                Abbreviation = "TES",
                ShortAbbreviation = "TE",
                Communities = new List<CheckableListTableViewModel>
                {
                    new CheckableListTableViewModel()
                }
            };
            var controller = NewNationController(mockRepositoryFacade.Object);

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);
        }

        /// <summary>
        /// Tests that attempting to save a new Nation saves the communities correctly.
        /// </summary>
        [TestMethod]
        public void New_GivenViewModel_SavesCommunitiesCorrectly()
        {
            var savedNation = default(Nation);
            var existingNations = new List<Nation>()
            {
                NationModels.GetValidNation()
            };

            var nationRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(existingNations);
            nationRepo.Setup(repo => repo.Save(It.IsAny<Nation>())).Callback<Nation>(nation => savedNation = nation);
            nationRepo.Setup(nationRepository => nationRepository.BeginTransaction()).Returns(new Mock<ITransaction>().Object);

            var selectedCommunity = new Community("Example Community", "ECA", 1);

            mockRepositoryFacade.RegisterMockRepository(nationRepo.Object);
            var communitiesList = new List<CheckableListTableViewModel>()
            {
                new CheckableListTableViewModel()
                {
                    Id = selectedCommunity.Id,
                    Checked = true,
                    Forced = false,
                    Label = "Example Community"
                },
                new CheckableListTableViewModel()
                {
                    Id = 2,
                    Checked = false,
                    Forced = false,
                    Label = "Not Selected Community"
                }
            };

            var nationViewModel = new NationViewModel()
            {
                Name = "Test Nation GBR",
                Abbreviation = "TNG",
                ShortAbbreviation = "TN",
                Communities = communitiesList
            };

            var controller = NewNationController(mockRepositoryFacade.Object);

            var returnResult = controller.New(nationViewModel);

            Assert.IsTrue(savedNation.Communities.Count == 1);
            Assert.AreEqual(selectedCommunity.Id, savedNation.Communities.First().Id);
        }

        /// <summary>
        /// Tests that having no selected community generates a model error on calling
        /// of the <see cref="NationController.New(NationViewModel)"/> method.
        /// </summary>
        [TestMethod]
        public void New_GivenNoSelectedCommunity_AddsModelError()
        {
            var controller = NewNationController(mockRepositoryFacade.Object);
            var viewModel = new NationViewModel()
            {
                Communities = new List<CheckableListTableViewModel>()
                {
                    new CheckableListTableViewModel(),
                    new CheckableListTableViewModel(),
                    new CheckableListTableViewModel()
                }
            };
            var result = controller.New(viewModel);
            var error = controller.ViewData.ModelState[nameof(viewModel.Communities)];
            Assert.AreEqual("A nation must have at least one Community associated.", error.Errors[0].ErrorMessage);
        }

        /// <summary>
        /// Tests that have no selected community generates a model error on calling of the
        /// <see cref="NationController.Update(NationViewModel)"/> method.
        /// </summary>
        [TestMethod]
        public void Update_GivenNoSelectedCommunity_AddsModelError()
        {
            var controller = NewNationController(mockRepositoryFacade.Object);
            var viewModel = new NationViewModel()
            {
                Communities = new List<CheckableListTableViewModel>()
                {
                    new CheckableListTableViewModel(),
                    new CheckableListTableViewModel(),
                    new CheckableListTableViewModel()
                }
            };
            var result = controller.Update(viewModel);
            var error = controller.ViewData.ModelState[nameof(viewModel.Communities)];
            Assert.AreEqual("A nation must have at least one Community associated.", error.Errors[0].ErrorMessage);
        }

        /// <summary>
        /// Create and return a new <see cref="NationController"/>.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> that the Nation Controller is constructed of.</param>
        /// <returns>A new <see cref="NationController"/>.</returns>
        private NationController NewNationController(UnitOfWork unitOfWork)
        {
            return new NationController(
                It.IsAny<ILogger>(),
                unitOfWork,
                new Mock<ISharePointWebService>().Object);
        }
    }
}
