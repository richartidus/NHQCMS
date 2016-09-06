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
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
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
        private NatoBodyViewModel AlliedCommandTransformationViewModel { get; set; }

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

            AlliedCommandTransformationViewModel = new NatoBodyViewModel()
            {
                Id = alliedCommandTransformationSystemId,
                Name = alliedCommandTransformationSystemName,
                Abbreviation = alliedCommandTransformationSystemAbbreviation,
            };

            AlliedCommandTransformationDomainModel = new NatoBody(
                alliedCommandTransformationSystemName,
                alliedCommandTransformationSystemId)
            {
                Abbreviation = alliedCommandTransformationSystemAbbreviation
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
                new NatoBody("Allied Command Operations", 2) { Abbreviation = "ACO" }
            };

            var repository = new Mock<GenericRepository<NatoBody>>();
            repository
                .Setup(r => r.Get(false))
                .Returns(natoBodies);
            _mockUnitOfWork.RegisterMockRepository(repository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var viewResult = controller.Index() as ViewResult;
            var viewModel = viewResult.Model as IEnumerable<NatoBodyViewModel>;

            Assert.AreEqual(2, viewModel.Count());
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
                .Setup(r => r.Get(false))
                .Returns(natoBodies);
            _mockUnitOfWork.RegisterMockRepository(repository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var viewResult = controller.Index() as ViewResult;
            var viewModel = viewResult.Model as IEnumerable<NatoBodyViewModel>;

            var item = viewModel.First();

            Assert.AreEqual(AlliedCommandTransformationDomainModel.Id, item.Id);
            Assert.AreEqual(AlliedCommandTransformationDomainModel.Name, item.Name);
            Assert.AreEqual(AlliedCommandTransformationDomainModel.Abbreviation, item.Abbreviation);
        }

        /// <summary>
        /// Ensure that the default new action of controller returns a view with an empty model for editing
        /// </summary>
        [TestMethod]
        public void NewActionDefaultActionReturnsEmptyModel_Test()
        {
            var controller = new NatoBodyController(MockObject.Get<ILogger>(), null, MockObject.Get<ISharePointWebService>());
            var view = controller.New() as ViewResult;
            var model = view.Model as NatoBodyViewModel;
            Assert.AreEqual(default(int), model.Id);
        }

        /// <summary>
        /// Ensure that when the controller fails to save the new NATO body that it returns the new view with model still intact
        /// </summary>
        [TestMethod]
        public void NewActionThrowsExceptionReturnsNewViewWithModel_Test()
        {
            var repository = RepositoryMockingHelpers
                .GetEmptyMockedRepository<GenericRepository<NatoBody>, NatoBody>();
            repository.Setup(r => r.Save(It.IsAny<NatoBody>()))
                .Throws<Exception>();
            _mockUnitOfWork.RegisterMockRepository(repository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());

            var model = AlliedCommandTransformationViewModel;

            var view = controller.New(model) as ViewResult;
            var returnedModel = view.Model as NatoBodyViewModel;

            Assert.AreEqual(model, returnedModel);
        }

        /// <summary>
        /// Enures that the new action will convert the view model into the domain model correctly
        /// </summary>
        [TestMethod]
        public void NewActionConvertsModelForRepositoryCorrectly_Test()
        {
            var natoBodies = new List<DocumentOwner>();

            var repository = RepositoryMockingHelpers
                .GetEmptyMockedRepository<GenericRepository<NatoBody>, NatoBody>();
            repository.Setup(r => r.Save(It.IsAny<NatoBody>()))
                .Callback<DocumentOwner>(natoBodies.Add);
            _mockUnitOfWork.RegisterMockRepository(repository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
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
            repository.Setup(r => r.Save(It.IsAny<NatoBody>()));
            _mockUnitOfWork.RegisterMockRepository(repository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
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

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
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
                new NatoBody(expectedName, expectedId) { Abbreviation = expectedAbbreviation },
                new NatoBody("Allied Command Transformations", 1) { Abbreviation = "ACT" },
            };

            var repository = new Mock<GenericRepository<NatoBody>>();
            repository.Setup(r => r.Get(It.IsAny<int>()))
                .Returns<int>(i => natoBodies.FirstOrDefault(b => b.Id == i));
            _mockUnitOfWork.RegisterMockRepository(repository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());

            var view = controller.Update(expectedId) as ViewResult;
            var model = view.Model as NatoBodyViewModel;
            Assert.AreEqual(expectedId, model.Id);
            Assert.AreEqual(expectedName, model.Name);
            Assert.AreEqual(expectedAbbreviation, model.Abbreviation);
        }

        /// <summary>
        /// Ensure that if the controller cannot find the nato body that it returns correct status code
        /// </summary>
        [TestMethod]
        public void UpdateActionNoNatoBodyFoundOnGet_Test()
        {
            var repository = new Mock<GenericRepository<NatoBody>>();
            repository.Setup(r => r.Get(It.IsAny<int>()))
                .Throws<EntityNotFoundException>();
            _mockUnitOfWork.RegisterMockRepository(repository.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var httpStatusErrorResult = controller.Update(2) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that once the controller updates the NATO body that it redirects to the index view
        /// </summary>
        [TestMethod]
        public void UpdateActionSucessRedirects_Test()
        {
            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Save(It.IsAny<NatoBody>()));
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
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

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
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

            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Save(It.IsAny<NatoBody>()))
                .Callback<DocumentOwner>(nb => savedDomainModel = nb);
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            controller.Update(AlliedCommandTransformationViewModel);

            Assert.AreEqual(AlliedCommandTransformationViewModel.Id, savedDomainModel.Id);
            Assert.AreEqual(AlliedCommandTransformationViewModel.Name, savedDomainModel.Name);
            Assert.AreEqual(AlliedCommandTransformationViewModel.Abbreviation, savedDomainModel.Abbreviation);
        }

        /// <summary>
        /// Ensures that if an exception is throw by the repository that controller handles the problem gracefully
        /// </summary>
        [TestMethod]
        public void UpdateActionRepositoryThrowsExceptionReturnsUpdateViewWithModel_Test()
        {
            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Save(It.IsAny<NatoBody>()))
                .Throws<Exception>();

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var result = controller.Update(AlliedCommandTransformationViewModel) as ViewResult;
            Assert.AreEqual(AlliedCommandTransformationViewModel, result.Model);
        }

        /// <summary>
        /// Test to ensure that http get requests to delete returns view with the model of the object to be deleted
        /// </summary>
        [TestMethod]
        public void HttpGetDeleteActionReturnsDeleteView_Test()
        {
            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Get(AlliedCommandTransformationViewModel.Id))
                .Returns(AlliedCommandTransformationDomainModel);
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var actionResult = controller.Archive(AlliedCommandTransformationViewModel.Id) as ViewResult;
            var viewModel = actionResult.Model as NatoBodyViewModel;

            Assert.AreEqual(AlliedCommandTransformationDomainModel.Id, viewModel.Id);
            Assert.AreEqual(AlliedCommandTransformationDomainModel.Abbreviation, viewModel.Abbreviation);
            Assert.AreEqual(AlliedCommandTransformationDomainModel.Name, viewModel.Name);
        }

        /// <summary>
        /// Asserts that when no entity is found it returns a 404 error
        /// </summary>
        [TestMethod]
        public void HttpGetDeleteActionNoNatoBodyFoundReturnNotFoundHttpErrorCode_Test()
        {
            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Get(It.IsAny<int>()))
                .Throws<EntityNotFoundException>();
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());

            var result = controller.Archive(1) as HttpStatusCodeResult;

            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)result.StatusCode);
        }

        /// <summary>
        /// Asserts that if an unexpected exception occurs that an error page is returned
        /// </summary>
        [TestMethod]
        public void HttpGetDeleteExceptionThrownReturnsErrorPage_Test()
        {
            const string exceptionErrorMessage = "Test Exception";

            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Get(It.IsAny<int>()))
                .Throws(new Exception(exceptionErrorMessage));
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var result = controller.Archive(1) as ViewResult;

            Assert.AreEqual(exceptionErrorMessage, result.ViewBag.ErrorMessage);
        }

        /// <summary>
        /// Asserts that on a successful delete the user is redirected to the delete screen
        /// </summary>
        [TestMethod]
        public void HttpPostDeleteActionRedirectsToIndexOnSuccess_Test()
        {
            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Archive(It.IsAny<int>()));
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var expectedRedirect = controller.Archive(AlliedCommandTransformationViewModel) as RedirectToRouteResult;
            Assert.AreEqual("Index", expectedRedirect.RouteValues["action"]);
        }

        /// <summary>
        /// Asserts that the repository is called for archiving
        /// </summary>
        [TestMethod]
        public void HttpPostDeleteActionCallsRepository_Test()
        {
            var archivedCalled = false;

            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Archive(AlliedCommandTransformationViewModel.Id))
                .Callback(() => archivedCalled = true);
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            controller.Archive(AlliedCommandTransformationViewModel);

            Assert.IsTrue(archivedCalled);
        }

        /// <summary>
        /// Assert that errors on delete result in delete view being returned with error message and error message
        /// </summary>
        [TestMethod]
        public void AssertDeleteErrorsShownToUser()
        {
            const string expectedErrorMessage = "Error Deleting";

            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Archive(It.IsAny<int>()))
                .Throws(new Exception(expectedErrorMessage));
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var result = controller.Archive(AlliedCommandTransformationViewModel) as ViewResult;

            var returnedErrorMessage =
                controller.ModelState.Values.FirstOrDefault().Errors.FirstOrDefault().ErrorMessage;

            Assert.AreEqual(returnedErrorMessage, expectedErrorMessage);
        }

        /// <summary>
        /// Asserts that errors on deletion returns the supplied view model back in the view
        /// </summary>
        [TestMethod]
        public void AssertDeleteErrorReturnsViewModelInView()
        {
            const string expectedErrorMessage = "Error Deleting";

            var repo = new Mock<GenericRepository<NatoBody>>();
            repo.Setup(r => r.Archive(It.IsAny<int>()))
                .Throws(new Exception(expectedErrorMessage));
            _mockUnitOfWork.RegisterMockRepository(repo.Object);

            var controller = new NatoBodyController(MockObject.Get<ILogger>(), _mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>());
            var result = controller.Archive(AlliedCommandTransformationViewModel) as ViewResult;
            var returnedModel = result.Model as NatoBodyViewModel;

            Assert.AreEqual(AlliedCommandTransformationViewModel, returnedModel);
        }
    }
}
