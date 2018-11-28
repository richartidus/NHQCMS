using System.Collections.Generic;
using System.Net.Mail;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.App.Web.Tests.TestShared;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Tests for the Group controller.
    /// </summary>
    [TestClass]
    public class GroupControllerTests
    {
        /// <summary>
        /// Makes sure the JoinList action returns the correct view and model.
        /// </summary>
        [TestMethod]
        public void GetJoinListView_Test()
        {
            var controller = GetGroupController();

            var result = controller.JoinList() as ViewResult;

            Assert.AreEqual("JoinList", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(JoinGroupViewModel));
        }

        /// <summary>
        /// Makes sure the Join action returns the correct view and model when a group ID is passed to it.
        /// </summary>
        [TestMethod]
        public void GetJoinView_Test()
        {
            var testGroupId = 1;

            var controller = GetGroupController();

            var result = controller.Join(testGroupId) as ViewResult;

            Assert.AreEqual("JoinRequest", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(RequestAccountViewModel));

            var model = result.Model as RequestAccountViewModel;
            Assert.AreEqual(testGroupId, model.GroupId);
            Assert.IsNotNull(model.GroupName);
            Assert.IsNotNull(model.UserTypes);
        }

        /// <summary>
        /// Makes sure the Join action returns an error page if a requested group doesn't exist.
        /// </summary>
        [TestMethod]
        public void GetJoinView_NonExistentGroup_Test()
        {
            var controller = GetGroupControllerWithNoGroups();

            var result = controller.Join(1) as ViewResult;

            AssertErrorView("Group Not Found", "The requested group could not be found.", result);
        }

        /// <summary>
        /// Makes sure the Join action returns an error page if the user attempts to request access to a group they are already in.
        /// </summary>
        [TestMethod]
        public void GetJoinView_ExistingAccount_Test()
        {
            var controller = GetGroupControllerWithExistingAccountForCurrentUser();

            var result = controller.Join(1) as ViewResult;

            AssertErrorView("Group Account Exists", "You already have an account for this group.", result);
        }

        /// <summary>
        /// Ensures that an exception is thrown if the user tries to join a non-existent group.
        /// </summary>
        [TestMethod]
        public void JoinGroup_NonExistentGroup_Test()
        {
            var controller = GetGroupControllerWithNoGroups();

            var viewModel = new RequestAccountViewModel
            {
                GroupId = 1,
                UserType = AccountRole.User
            };

            var result = controller.Join(viewModel) as ViewResult;
            AssertErrorView("Group Not Found", "The requested group could not be found.", result);
        }

        /// <summary>
        /// Makes sure the Join action returns an error page if the user attempts to request access to a group they are already in.
        /// </summary>
        [TestMethod]
        public void JoinGroup_ExistingAccount_Test()
        {
            var controller = GetGroupControllerWithExistingAccountForCurrentUser();

            var viewModel = new RequestAccountViewModel
            {
                GroupId = 1,
                UserType = AccountRole.User,
                Reason = "I need access."
            };

            var result = controller.Join(viewModel) as ViewResult;

            AssertErrorView("Group Account Exists", "You already have an account for this group.", result);
        }

        /// <summary>
        /// Makes sure the join group action works correctly when the user is requesting to have the user role.
        /// </summary>
        [TestMethod]
        public void JoinGroupAsUser_Test()
        {
            var mockRepository = UnitOfWorkMocker.MockUnitOfWork();
            var mockUrlService = new Mock<IUrlService>();
            var mockMail = new Mock<IMailHandler>();
            var mockNationRepo = UnitOfWorkMocker.MockNationSetup();

            var sampleGroup = GroupModels.GetValidGroup();
            var sampleAccount = new Mock<Account>();
            sampleAccount.SetupGet(account => account.Group).Returns(sampleGroup);
            sampleAccount.Object.Role = AccountRole.HeadOfDelegation;
            sampleAccount.SetupGet(account => account.User).Returns(new User(2));
            sampleAccount.Object.Status = AccountStatus.Activated;
            sampleAccount.Object.User.Nationality = mockNationRepo.Object.Get(1);
            sampleAccount.Object.ReceiveEmailActionNotifications = false;
            sampleAccount.Object.ReceiveEmailInformationNotifications = false;
            sampleGroup.Accounts = new List<Account> { sampleAccount.Object };

            var mockGroupRepository = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Group>, Group>(
                    new List<Group> { sampleGroup });
            var mockAccountRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(new Account[] { sampleAccount.Object });
            var mockUserRepo = UnitOfWorkMocker.MockUserSetup();
            mockUserRepo.Setup(repository => repository.BeginTransaction()).Returns(new Mock<ITransaction>().Object);

            mockRepository.RegisterMockRepository(mockAccountRepo.Object);
            mockRepository.RegisterMockRepository(mockUserRepo.Object);
            mockRepository.RegisterMockRepository(mockNationRepo.Object);
            mockRepository.RegisterMockRepository(mockGroupRepository.Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockUrlService.Object,
                mockMail.Object,
                MockObject.Get<ISharePointWebService>(),
                MockObject.Get<IDocumentCollaborationService>(),
                MockObject.Get<PermissionChecker>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            var viewModel = new RequestAccountViewModel
            {
                GroupId = 1,
                UserType = AccountRole.User,
                Reason = "I need access to the group."
            };

            var result = controller.Join(viewModel) as RedirectToRouteResult;

            mockAccountRepo.Verify(a => a.Save(It.IsAny<Account>()));
            Assert.AreEqual("JoinList", result.RouteValues["action"]);
        }

        /// <summary>
        /// Makes sure the join group action works correctly when the user is requesting to have the HoD role.
        /// </summary>
        [TestMethod]
        public void JoinGroupAsHoD_Test()
        {
            var mockRepository = UnitOfWorkMocker.MockUnitOfWork();
            var mockMail = new Mock<IMailHandler>();
            mockMail.Setup(handler => handler.NewMailMessageFromSystem(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(new MailMessage());

            var mockUrlService = new Mock<IUrlService>();

            mockRepository.RegisterMockRepository(UserMocks.GetMockGroupRepoWithGroup(true, AccountRole.GroupManager, 2).Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser(Statuses.National).Object);

            var mockAccountRepo = GetMockAccountRepoWithAccountAndCallback();
            mockRepository.RegisterMockRepository(mockAccountRepo.Object);
            mockRepository.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockUrlService.Object,
                mockMail.Object,
                MockObject.Get<ISharePointWebService>(),
                MockObject.Get<IDocumentCollaborationService>(),
                MockObject.Get<PermissionChecker>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            var viewModel = new RequestAccountViewModel
            {
                GroupId = 1,
                UserType = AccountRole.HeadOfDelegation,
                Reason = "I am a HoD. Let me in."
            };

            var result = controller.Join(viewModel) as RedirectToRouteResult;

            mockAccountRepo.Verify(a => a.Save(It.IsAny<Account>()));
            Assert.AreEqual("JoinList", result.RouteValues["action"]);
        }

        /// <summary>
        /// Makes sure model errors are correctly handled for the join group action.
        /// </summary>
        [TestMethod]
        public void JoinGroup_InvalidModel_Test()
        {
            var controller = GetGroupController();
            controller.ModelState.AddModelError("Test", "Test");

            var viewModel = new RequestAccountViewModel();

            var result = controller.Join(viewModel) as ViewResult;

            Assert.AreEqual("JoinRequest", result.ViewName);
        }

        /// <summary>
        /// Gets a mock account repository with a account in it and callbacks set up on save.
        /// </summary>
        /// <returns>Mock account repository containing an account and with callbacks set up on it.</returns>
        private Mock<GenericRepository<Account>> GetMockAccountRepoWithAccountAndCallback()
        {
            var mockAccounts = new List<Account>()
            {
                UserMocks.GetMockAccount(AccountRole.GroupManager)
            };
            var mockAccountRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(mockAccounts);
            mockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback(
                (Account account) =>
                {
                    Assert.AreEqual(UserMocks.GetMockGroup().Id, account.Group.Id);
                    Assert.AreEqual(UserMocks.GetMockUser().Id, account.User.Id);
                });

            return mockAccountRepo;
        }

        /// <summary>
        /// Asserts that a ViewResult is an ErrorAlert view with the passed paramaters.
        /// </summary>
        /// <param name="expectedTitle">The expected title of the error view.</param>
        /// <param name="expectedMessage">The expected message of the error view.</param>
        /// <param name="result">The ViewResult to check for the error view.</param>
        private void AssertErrorView(string expectedTitle, string expectedMessage, ViewResult result)
        {
            Assert.AreEqual(@"~\Views\Shared\ErrorAlert.cshtml", result.ViewName);
            Assert.AreEqual(expectedTitle, result.ViewBag.ErrorTitle);
            Assert.AreEqual(expectedMessage, result.ViewBag.ErrorMessage);
        }

        private GroupController GetGroupControllerWithNoGroups()
        {
            var mockRepository = UnitOfWorkMocker.MockUnitOfWork();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();
            mockRepository.RegisterMockRepository(GetGroupRepoWithNoGroup().Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockUrlService.Object,
                mockMail.Object,
                MockObject.Get<ISharePointWebService>(),
                MockObject.Get<IDocumentCollaborationService>(),
                MockObject.Get<PermissionChecker>());
            return controller;
        }

        /// <summary>
        /// Gets a group repository with no groups in it.
        /// </summary>
        /// <returns></returns>
        private Mock<GenericRepository<Group>> GetGroupRepoWithNoGroup()
        {
            var mockGroupRepo = new Mock<GenericRepository<Group>> { DefaultValue = DefaultValue.Mock };
            mockGroupRepo.Setup(repo => repo.Get(false)).Returns(new List<Group>());
            mockGroupRepo.Setup(r => r.Get((int)1)).Throws<EntityNotFoundException>();

            return mockGroupRepo;
        }

        /// <summary>
        /// Gets a group controller with repositories that have a group and user account in them.
        /// </summary>
        /// <returns>Controller with a user and group account in it.</returns>
        private GroupController GetGroupControllerWithExistingAccountForCurrentUser()
        {
            var mockRepository = UnitOfWorkMocker.MockUnitOfWork();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();
            mockRepository.RegisterMockRepository(UserMocks.GetMockGroupRepoWithGroup(true).Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockUrlService.Object,
                mockMail.Object,
                MockObject.Get<ISharePointWebService>(),
                MockObject.Get<IDocumentCollaborationService>(),
                MockObject.Get<PermissionChecker>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            return controller;
        }

        /// <summary>
        /// Gets a group controller using mocked repositories/services.
        /// </summary>
        /// <returns>Group controller with mocked constructor args.</returns>
        private GroupController GetGroupController()
        {
            var mockRepository = UnitOfWorkMocker.MockUnitOfWork();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            mockRepository.RegisterMockRepository(UserMocks.GetMockGroupRepoWithGroup(false).Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockUrlService.Object,
                mockMail.Object,
                MockObject.Get<ISharePointWebService>(),
                MockObject.Get<IDocumentCollaborationService>(),
                MockObject.Get<PermissionChecker>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            return controller;
        }
    }
}
