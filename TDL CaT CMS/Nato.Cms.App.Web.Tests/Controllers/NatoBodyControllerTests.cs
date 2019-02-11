using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.NatoBodies;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Tests for the <see cref="NatoBodyController"/>
    /// </summary>
    [TestClass]
    public class NatoBodyControllerTests
    {
        /// <summary>
        /// Mock unit of work for testing interaction with the database.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// View model used within tests
        /// </summary>
        private NatoBodyItemViewModel AlliedCommandTransformationViewModel { get; set; }

        /// <summary>
        /// ACT domain model for use in tests
        /// </summary>
        private NatoBody AlliedCommandTransformationDomainModel { get; set; }

        /// <summary>
        /// Contains setup code common to majority of tests
        /// </summary>
        [TestInitialize]
        public void TestSetUp()
        {
            const int alliedCommandTransformationSystemId = 1;
            const string alliedCommandTransformationSystemName = "Allied Command Transformations";
            const string alliedCommandTransformationSystemAbbreviation = "ACT";

            AlliedCommandTransformationViewModel = new NatoBodyItemViewModel()
            {
                Id = alliedCommandTransformationSystemId,
                Name = alliedCommandTransformationSystemName,
                Abbreviation = alliedCommandTransformationSystemAbbreviation,
            };

            AlliedCommandTransformationDomainModel = new NatoBody(
                alliedCommandTransformationSystemName,
                alliedCommandTransformationSystemId)
            {
                Abbreviation = alliedCommandTransformationSystemAbbreviation,
                NatoAgencies = new List<NatoAgency>()
            };

            _mockUnitOfWork = new Mock<UnitOfWork>();
        }

        /// <summary>
        /// Ensures that the controller returns a view containing a model with correct number of
        /// </summary>
        [TestMethod]
        public void IndexActionContainsModels_Test()
        {
            var natoBodies = new[]
            {
                AlliedCommandTransformationDomainModel,
                new NatoBody("Allied Command Operations", 2) { Abbreviation = "ACO", NatoAgencies = new List<NatoAgency>() }
            };

            var repository = new Mock<GenericRepository<NatoBody>>();
            repository
                .Setup(r => r.UnderlyingDbSet(false))
                .Returns(natoBodies.AsQueryable());
            var userRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User>
                {
                    UserModels.GetValidUser()
                });

            _mockUnitOfWork.RegisterMockRepository(repository.Object);
            _mockUnitOfWork.RegisterMockRepository(userRepo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);
            var viewResult = controller.Index() as ViewResult;
            var viewModel = viewResult.Model as NatoBodyViewModel;

            Assert.AreEqual(2, viewModel.Bodies.Count());
        }

        /// <summary>
        /// Ensure that the domain models are converted correctly to view models
        /// </summary>
        [TestMethod]
        public void IndexActionConvertsDomainModel_Test()
        {
            var natoBodies = new[]
            {
                AlliedCommandTransformationDomainModel
            };

            var repository = new Mock<GenericRepository<NatoBody>>();
            repository
                .Setup(r => r.UnderlyingDbSet(false))
                .Returns(natoBodies.AsQueryable());
            var userRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User>
                {
                    UserModels.GetValidUser()
                });

            _mockUnitOfWork.RegisterMockRepository(repository.Object);
            _mockUnitOfWork.RegisterMockRepository(userRepo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);
            var viewResult = controller.Index() as ViewResult;
            var viewModel = viewResult.Model as NatoBodyViewModel;

            var item = viewModel.Bodies.First();

            Assert.AreEqual(AlliedCommandTransformationDomainModel.Id, item.Id);
            Assert.AreEqual(AlliedCommandTransformationDomainModel.Name, item.Name);
            Assert.AreEqual(AlliedCommandTransformationDomainModel.Abbreviation, item.Abbreviation);
        }

        /// <summary>
        /// Enures that the new action will convert the view model into the domain model correctly
        /// </summary>
        [TestMethod]
        public void NewActionConvertsModelForRepositoryCorrectly_Test()
        {
            var natoBodies = new List<DocumentOwner>();

            var documentOwnerRepo = new Mock<GenericRepository<DocumentOwner>>();
            var natoBodyRepo = RepositoryMockingHelpers
                .GetEmptyMockedRepository<GenericRepository<NatoBody>, NatoBody>();
            natoBodyRepo.Setup(r => r.Save(It.IsAny<NatoBody>()))
                .Callback<DocumentOwner>(natoBodies.Add);
            _mockUnitOfWork.RegisterMockRepository(natoBodyRepo.Object);
            _mockUnitOfWork.RegisterMockRepository(documentOwnerRepo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var viewModel = AlliedCommandTransformationViewModel;
            controller.New(viewModel);
            var newBody = natoBodies.First();
            Assert.AreEqual(viewModel.Name, newBody.Name);
            Assert.AreEqual(viewModel.Abbreviation, newBody.Abbreviation);
        }

        /// <summary>
        /// Ensure that the action redirects to the index when save is successful
        /// </summary>
        [TestMethod]
        public void NewActionSuccessRedirectsToIndex_Test()
        {
            var repository = RepositoryMockingHelpers
                .GetEmptyMockedRepository<GenericRepository<NatoBody>, NatoBody>();
            var documentOwnerRepository = RepositoryMockingHelpers
                .GetEmptyMockedRepository<GenericRepository<DocumentOwner>, DocumentOwner>();
            repository.Setup(r => r.Save(It.IsAny<NatoBody>()));
            _mockUnitOfWork.RegisterMockRepository(repository.Object);
            _mockUnitOfWork.RegisterMockRepository(documentOwnerRepository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var viewModel = AlliedCommandTransformationViewModel;
            var redirectResult = controller.New(viewModel) as RedirectToRouteResult;

            Assert.IsNotNull(redirectResult);
            Assert.AreEqual(redirectResult.RouteValues["action"], "Index");
        }

        /// <summary>
        /// Ensure that if a model fails validation the controller returns the new view with model still intact
        /// </summary>
        [TestMethod]
        public void NewActionModelStateErrorReturnsViewWithModel_Test()
        {
            var repository = new Mock<GenericRepository<NatoBody>>();
            repository.Setup(r => r.Save(It.IsAny<NatoBody>()));
            _mockUnitOfWork.RegisterMockRepository(repository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.New(AlliedCommandTransformationViewModel) as ViewResult;

            Assert.AreEqual(AlliedCommandTransformationViewModel, actionResult.Model);
        }

        /// <summary>
        /// Test ensures that requesting carrying out the update action with an id returns the correct details for editing
        /// </summary>
        [TestMethod]
        public void UpdateActionWithIdReturnsCorrectViewModel_Test()
        {
            const int expectedId = 3;
            const string expectedName = "Allied Command Operations";
            const string expectedAbbreviation = "ACO";

            var natoBodies = new List<NatoBody>
            {
                new NatoBody(expectedName, expectedId) { Abbreviation = expectedAbbreviation, NatoAgencies = new List<NatoAgency>() },
                new NatoBody("Allied Command Transformations", 1) { Abbreviation = "ACT", NatoAgencies = new List<NatoAgency>() },
            };

            var documentOwnerRepo = new Mock<GenericRepository<DocumentOwner>>();
            var natoBodyRepo = new Mock<GenericRepository<NatoBody>>();
            natoBodyRepo.Setup(r => r.Get(It.IsAny<int>(), It.IsAny<bool>()))
                .Returns<int, bool>((natoBody, isarchived) => natoBodies.FirstOrDefault(b => b.Id == natoBody));
            _mockUnitOfWork.RegisterMockRepository(natoBodyRepo.Object);
            _mockUnitOfWork.RegisterMockRepository(documentOwnerRepo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

            var view = controller.Update(expectedId) as ViewResult;
            var model = view.Model as NatoBodyItemViewModel;
            Assert.AreEqual(expectedId, model.Id);
            Assert.AreEqual(expectedName, model.Name);
            Assert.AreEqual(expectedAbbreviation, model.Abbreviation);
        }

        /// <summary>
        /// Ensure that once the controller updates the NATO body that it redirects to the index view
        /// </summary>
        [TestMethod]
        public void UpdateActionSucessRedirects_Test()
        {
            var documentOwnerRepo = new Mock<GenericRepository<DocumentOwner>>();
            var natoBodyRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoBody>, NatoBody>(new[] { AlliedCommandTransformationDomainModel });
            natoBodyRepo.Setup(r => r.Save(It.IsAny<NatoBody>()));

            _mockUnitOfWork.RegisterMockRepository(natoBodyRepo.Object);
            _mockUnitOfWork.RegisterMockRepository(documentOwnerRepo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var redirectResult = controller.Update(AlliedCommandTransformationViewModel) as RedirectToRouteResult;

            Assert.AreEqual("Index", redirectResult.RouteValues["action"]);
        }

        /// <summary>
        /// Test to ensure that if the model fails validation it returns the update view with model intact
        /// </summary>
        [TestMethod]
        public void UpdateActionValidationFailsReturnsUpdateViewWithModel_Test()
        {
            var repo = UnitOfWorkMocker.MockNatoBodySetup().Object;
            _mockUnitOfWork.RegisterMockRepository(repo);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            controller.ModelState.AddModelError("Test", "Error");
            var result = controller.Update(AlliedCommandTransformationViewModel) as ViewResult;

            Assert.AreEqual(AlliedCommandTransformationViewModel, result.Model);
        }

        /// <summary>
        /// Ensures the controller convert the view model correctly an stores it in the repository
        /// </summary>
        [TestMethod]
        public void UpdateActionAddsViewModelToRepository_Test()
        {
            DocumentOwner savedDomainModel = null;

            var documentOwnerRepo = new Mock<GenericRepository<DocumentOwner>>();
            var natoBodyRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoBody>, NatoBody>(new[] { AlliedCommandTransformationDomainModel });
            natoBodyRepo.Setup(r => r.Save(It.IsAny<NatoBody>()))
                .Callback<DocumentOwner>(nb => savedDomainModel = nb);
            _mockUnitOfWork.RegisterMockRepository(natoBodyRepo.Object);
            _mockUnitOfWork.RegisterMockRepository(documentOwnerRepo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            controller.Update(AlliedCommandTransformationViewModel);

            Assert.AreEqual(AlliedCommandTransformationViewModel.Id, savedDomainModel.Id);
            Assert.AreEqual(AlliedCommandTransformationViewModel.Name, savedDomainModel.Name);
            Assert.AreEqual(AlliedCommandTransformationViewModel.Abbreviation, savedDomainModel.Abbreviation);
        }


        /// <summary>
        /// Test to ensure that http get requests to delete returns view with the model of the object to be deleted
        /// </summary>
        [TestMethod]
        public void HttpGetDeleteActionReturnsDeleteView_Test()
        {
            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Get(AlliedCommandTransformationViewModel.Id, It.IsAny<bool>()))
                .Returns(AlliedCommandTransformationDomainModel);
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var actionResult = controller.Archive(AlliedCommandTransformationViewModel.Id) as ViewResult;
            var viewModel = actionResult.Model as NatoBodyItemViewModel;

            Assert.AreEqual(AlliedCommandTransformationDomainModel.Id, viewModel.Id);
            Assert.AreEqual(AlliedCommandTransformationDomainModel.Abbreviation, viewModel.Abbreviation);
            Assert.AreEqual(AlliedCommandTransformationDomainModel.Name, viewModel.Name);
        }

        /// <summary>
        /// Asserts that on a successful delete the user is redirected to the delete screen
        /// </summary>
        [TestMethod]
        public void HttpPostDeleteActionRedirectsToIndexOnSuccess_Test()
        {
            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Get(AlliedCommandTransformationViewModel.Id, It.IsAny<bool>()))
                .Returns(AlliedCommandTransformationDomainModel);
            repo.Setup(r => r.Archive(It.IsAny<int>()));
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            var expectedRedirect = controller.Archive(AlliedCommandTransformationViewModel) as RedirectToRouteResult;
            Assert.AreEqual("Index", expectedRedirect.RouteValues["action"]);
        }

        /// <summary>
        /// Asserts that the repository is called for archiving
        /// </summary>
        [TestMethod]
        public void HttpPostDeleteActionCallsRepository_Test()
        {
            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Get(AlliedCommandTransformationViewModel.Id, It.IsAny<bool>()))
                .Returns(AlliedCommandTransformationDomainModel);
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            controller.Archive(AlliedCommandTransformationViewModel);

            repo.Verify(repository => repository.Archive(It.IsAny<NatoBody>(), true));
        }
    }
}
