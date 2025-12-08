using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;
using Nato.Cms.App.Web.Services.ListBuilderService;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Tests for the Request Access controller.
    /// </summary>
    [TestClass]
    public class RequestAccessControllerTests
    {
        /// <summary>
        /// Makes sure that the Index Get action returns the request access form.
        /// </summary>
        [TestMethod]
        public void RequestAccessGetIndex_Test()
        {
            var controller = GetController();

            var result = controller.Index() as ViewResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(AccessRequestViewModel));
        }

        /// <summary>
        /// Makes sure that the <see cref="RequestAccessController.Index()"/> method returns
        /// the request access form, with the correct <see cref="MilitaryService"/> select list.
        /// </summary>
        [TestMethod]
        public void Index_GivenRequestForIndexPage_ReturnsModelWithMilitaryServices()
        {
            const string testServiceName = "Test Service";
            const int testServiceId = 1;
            const int expectedNumberOfMilitaryServices = 1;
            var controller = GetController();

            var result = controller.Index() as ViewResult;

            var model = result.Model as AccessRequestViewModel;
            var militaryServiceItems = model.MilitaryServices.ToList();
            Assert.AreEqual(expectedNumberOfMilitaryServices, militaryServiceItems.Count);
            Assert.AreEqual(testServiceName, militaryServiceItems.First().Text);
            Assert.AreEqual(testServiceId.ToString(), militaryServiceItems.First().Value);
        }

        /// <summary>
        /// Ensures that any DB changes are rolled back and that an exception is thrown should something go wrong.
        /// </summary>
        [TestMethod]
        public void ExceptionRollsBackAndThrows_Test()
        {
            var mockUnitOfWork = default(Mock<UnitOfWork>);
            var controller = GetController(out mockUnitOfWork);

            var mockUserRepo = UnitOfWorkMocker.MockUserSetup();
            var mockTransaction = new Mock<ITransaction>();
            mockUserRepo.Setup(repo => repo.BeginTransaction()).Returns(mockTransaction.Object);

            mockUserRepo.Setup(userRepo => userRepo.Save(It.IsAny<User>())).Throws(new Exception());

            mockUnitOfWork.RegisterMockRepository(mockUserRepo.Object);

            try
            {
                controller.Index(GetValidModel());
                Assert.Fail("An exception was not thrown.");
            }
            catch
            {
                mockTransaction.Verify(transaction => transaction.Rollback());
                mockTransaction.Verify(transaction => transaction.Commit(), Times.Never);
            }
        }

        /// <summary>
        /// Ensures that the controller returns the request access form with errors if the ModelState contains a failed validation.
        /// </summary>
        [TestMethod]
        public void InvalidRequestAccessViewModel_Test()
        {
            var controller = GetController();
            controller.ModelState.AddModelError("TestError", "Test Error");
            var model = new AccessRequestViewModel();
            model.UserType = AccountRole.User;

            var result = controller.Index(model) as ViewResult;

            Assert.IsFalse(controller.ModelState.IsValid);
            Assert.IsNotNull(result);
            Assert.AreEqual("Index", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(AccessRequestViewModel));
        }

        /// <summary>
        /// Gets a mocked user repository with a mocked transaction in it.
        /// </summary>
        /// <returns></returns>
        private Mock<GenericRepository<User>> GetMockUserRepoWithMockTransaction()
        {
            var mockUserRepo = UnitOfWorkMocker.MockUserSetup();

            var mockTransaction = new Mock<ITransaction>();
            mockUserRepo.Setup(repo => repo.BeginTransaction()).Returns(mockTransaction.Object);

            return mockUserRepo;
        }

        /// <summary>
        /// Gets a valid AccessRequestViewModel for use in tests.
        /// </summary>
        /// <returns>AccessRequestViewModel with valid data.</returns>
        private AccessRequestViewModel GetValidModel()
        {
            var model = new AccessRequestViewModel
            {
                Status = Statuses.Industry,
                TitleId = 1,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = 1,
                Organisation = "borwell Ltd.",
                GroupId = 1,
                UserType = AccountRole.User,
                Position = "Software Engineer",
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                AddressLine3 = "Geraldine Road",
                City = "Malvern",
                ZipCode = "WR14 3SZ",
                CountryId = 1
            };

            return model;
        }

        /// <summary>
        /// Gets a request access controller with mocked services to use during testing.
        /// </summary>
        /// <param name="mockUnitOfWork">RepositoryFacade used to construct controller. Can be used later to configure moq (setup, callback etc.).</param>
        /// <returns>RequestAccessController with mocked facades and services.</returns>
        private RequestAccessController GetController(out Mock<UnitOfWork> mockUnitOfWork)
        {
            mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockUnitOfWork.RegisterMockRepository(GetMockUserRepoWithMockTransaction().Object);
            mockUnitOfWork.RegisterMockRepository(GetMockCommunityRepository());
            mockUnitOfWork.RegisterMockRepository(GetMockMilitaryServiceRepository());
            mockUnitOfWork.RegisterMockRepository(GetMockOfficeSymbolRepository());
            mockUnitOfWork.RegisterMockRepository(GetMockMultinationalOrganisationRepository());
            var mockUrlService = new Mock<IUrlService>();
            var mockMailHandler = new Mock<IMailHandler>();
            var mockLogger = new Mock<ILogger>();

            var controller = new RequestAccessController(
                mockLogger.Object,
                mockUnitOfWork.Object,
                mockUrlService.Object,
                mockMailHandler.Object,
                MockObject.Get<ISharePointWebService>(),
                MockObject.Get<INatoRankTitleService>(),
                MockObject.Get<INationService>(),
                MockObject.Get<INatoAgencyService>(),
                MockObject.Get<ISupportStaffService>(),
                MockObject.Get<IMultinationalOrganisationService>(),
                MockObject.Get<INatoBodyService>(),
                MockObject.Get<PermissionChecker>(),
                MockObject.Get<IListBuilderService>());

            return controller;
        }

        /// <summary>
        /// Gets a repository with mocked communities.
        /// </summary>
        /// <returns>Repository with mocked communities.</returns>
        private static GenericRepository<Community> GetMockCommunityRepository()
        {
            var sampleCommunities = new List<Community>
            {
                new Community("North Atlantic Treaty Organisation", "NATO") { IsNatoCommunity = true }
            };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples
                <GenericRepository<Community>, Community>(sampleCommunities);

            return mockRepository.Object;
        }

        /// <summary>
        /// Gets a repository with mocked <see cref="MilitaryService"/> entities.
        /// </summary>
        /// <returns>Repository with mocked <see cref="MilitaryService"/> entities.</returns>
        private static GenericRepository<MilitaryService> GetMockMilitaryServiceRepository()
        {
            var sampleServices = new List<MilitaryService>
            {
                new MilitaryService("Test Service", "TS", 1)
            };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples
                <GenericRepository<MilitaryService>, MilitaryService>(sampleServices);

            return mockRepository.Object;
        }

        /// <summary>
        /// Gets a repository with mocked <see cref="OfficeSymbol"/> entities.
        /// </summary>
        /// <returns>Repository with mocked <see cref="OfficeSymbol"/> entities.</returns>
        private static GenericRepository<OfficeSymbol> GetMockOfficeSymbolRepository()
        {
            var sampleOfficeSymbols = new List<OfficeSymbol>
            {
                OfficeSymbolModels.GetValidOfficeSymbol()
            };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples
                <GenericRepository<OfficeSymbol>, OfficeSymbol>(sampleOfficeSymbols);

            return mockRepository.Object;
        }

        /// <summary>
        /// Gets a repository with mocked <see cref="MultinationalOrganisation"/> entities.
        /// </summary>
        /// <returns>Repository with mocked <see cref="MultinationalOrganisation"/> entities.</returns>
        private static GenericRepository<MultinationalOrganisation> GetMockMultinationalOrganisationRepository()
        {
            var sampleMultinationalOrganisations = new List<MultinationalOrganisation>
            {
                MultinationalOrganisationModels.GetValidMultinationalOrganisation()
            };
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples
                <GenericRepository<MultinationalOrganisation>, MultinationalOrganisation>(sampleMultinationalOrganisations);

            return mockRepository.Object;
        }

        /// <summary>
        /// Gets a request access controller with mocked services to use during testing.
        /// </summary>
        /// <returns>RequestAccessController constructed with basic mocked facades and services.</returns>
        private RequestAccessController GetController()
        {
            var mockFacade = default(Mock<UnitOfWork>);
            return GetController(out mockFacade);
        }
    }
}
