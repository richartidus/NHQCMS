using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Nations;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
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
        /// Mock service for use in tests.
        /// </summary>
        private Mock<INationService> _nationService;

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
            var communities = new List<Community>()
            {
                CommunityModels.GetValidCommunity()
            };

            var returnedNations = new List<Nation>()
            {
                NationModels.GetValidNation(1),
                NationModels.GetValidNation(2),
                NationModels.GetValidNation(3),
                NationModels.GetValidNation(4),
                NationModels.GetValidNation(5)
            };

            _nationService = new Mock<INationService>();
            _nationService.Setup(x => x.Get(It.IsAny<int>(), false)).Returns(returnedNations.First());
            _nationService.Setup(x => x.GetAll(false)).Returns(returnedNations.AsQueryable());
            mockRepositoryFacade = UnitOfWorkMocker.MockUnitOfWork();
            mockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockCommunitySetup().Object);
            PrepareSampleNationRepository();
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
            var model = view.Model as NationItemViewModel;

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
            var viewModel = new NationItemViewModel()
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "UK",
                Name = "Test Nation",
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

            _nationService.Verify(x => x.Create(It.IsAny<Nation>()), Times.Once());
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {
            var viewModel = new NationItemViewModel()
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
            var userRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User>
                {
                    UserModels.GetValidUser()
                });
            mockRepositoryFacade.RegisterMockRepository(userRepo.Object);
            var controller = NewNationController(mockRepositoryFacade.Object);
            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);
            var view = controller.Index() as ViewResult;

            Assert.IsNotNull(view);
            var model = view.Model as NationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(5, model.Nations.Count());
        }

        /// <summary>
        /// Ensure that action to update a nation with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateNation_Test()
        {
            var viewModel = new NationItemViewModel()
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

            _nationService.Verify(service => service.Update(It.IsAny<Nation>(), It.IsAny<string>()), Times.Once());
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Ensures that the controller handles models that fail validation correctly
        /// </summary>
        [TestMethod]
        public void UpdateNationModelFailsValidation_Test()
        {
            var viewModel = new NationItemViewModel()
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
            var mockNationRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(new[] { NationModels.GetValidNation() });
            mockRepositoryFacade.RegisterMockRepository(mockNationRepo.Object);

            _nationService
                .Setup(service => service.Update(It.IsAny<Nation>(), It.IsAny<string>()))
                .Throws<ModelInvalidException>();

            var viewModel = new NationItemViewModel()
            {
                Id = 1,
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
        /// Create and return a new <see cref="NationController"/>.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> that the Nation Controller is constructed of.</param>
        /// <returns>A new <see cref="NationController"/>.</returns>
        private NationController NewNationController(UnitOfWork unitOfWork)
        {
            return new NationController(
                It.IsAny<ILogger>(),
                unitOfWork,
                _nationService.Object);
        }
    }
}
