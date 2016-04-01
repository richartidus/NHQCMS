using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.App.Web.Tests.TestShared;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the Group controller.
    /// </summary>
    [TestClass]
    public class GroupController_Tests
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
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable<JoinGroupListViewModel>));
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
                UserType = Role.NatoUser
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
                UserType = Role.NatoUser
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
            var mockMembershipService = UserMocks.GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockUrlService = new Mock<IUrlService>();
            var mockMail = new Mock<IMailHandler>();
            var mockNotification = new Mock<INotificationService>();
            mockRepository.RegisterMockRepository(UserMocks.GetMockGroupRepoWithGroup(false).Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser().Object);

            var mockAccountRepo = GetMockAccountRepoWithAccountAndCallback();
            mockRepository.RegisterMockRepository(mockAccountRepo.Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockMembershipService.Object,
                mockProfile.Object,
                mockUrlService.Object,
                mockMail.Object,
                mockNotification.Object);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            var viewModel = new RequestAccountViewModel
            {
                GroupId = 1,
                UserType = Role.NatoUser,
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
            var mockMembershipService = UserMocks.GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();
            var mockNotification = new Mock<INotificationService>();

            mockRepository.RegisterMockRepository(UserMocks.GetMockGroupRepoWithGroup(false).Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser().Object);

            var mockAccountRepo = GetMockAccountRepoWithAccountAndCallback();
            mockRepository.RegisterMockRepository(mockAccountRepo.Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockMembershipService.Object,
                mockProfile.Object,
                mockUrlService.Object,
                mockMail.Object,
                mockNotification.Object);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            var viewModel = new RequestAccountViewModel
            {
                GroupId = 1,
                UserType = Role.NatoHeadOfDelegation,
                Reason = "I am a HoD. Let me in."
            };

            var result = controller.Join(viewModel) as RedirectToRouteResult;

            mockAccountRepo.Verify(a => a.Save(It.IsAny<Account>()));
            Assert.AreEqual("JoinList", result.RouteValues["action"]);
        }

        /// <summary>
        /// Gets a mock account repository with a account in it and callbacks set up on save.
        /// </summary>
        /// <returns>Mock account repository containing an account and with callbacks set up on it.</returns>
        private Mock<GenericRepository<Account>> GetMockAccountRepoWithAccountAndCallback()
        {
            var mockAccountRepo = new Mock<GenericRepository<Account>> { DefaultValue = DefaultValue.Mock };
            mockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback(
                (Account account) =>
                {
                    Assert.AreEqual(UserMocks.GetMockGroup().Id, account.Group.Id);
                    Assert.AreEqual(UserMocks.GetMockUser().Id, account.User.Id);
                });

            return mockAccountRepo;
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
            var mockMembershipService = UserMocks.GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();
            var mockNotification = new Mock<INotificationService>();
            mockRepository.RegisterMockRepository(GetGroupRepoWithNoGroup().Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockMembershipService.Object,
                mockProfile.Object,
                mockUrlService.Object,
                mockMail.Object,
                mockNotification.Object);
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
            var mockMembershipService = UserMocks.GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();
            var mockNotification = new Mock<INotificationService>();
            mockRepository.RegisterMockRepository(UserMocks.GetMockGroupRepoWithGroup(true).Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockMembershipService.Object,
                mockProfile.Object,
                mockUrlService.Object,
                mockMail.Object,
                mockNotification.Object);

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
            var mockMembershipService = UserMocks.GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();
            var mockNotification = new Mock<INotificationService>();

            mockRepository.RegisterMockRepository(UserMocks.GetMockGroupRepoWithGroup(false).Object);
            mockRepository.RegisterMockRepository(UserMocks.GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(
                mockLogger.Object,
                mockRepository.Object,
                mockMembershipService.Object,
                mockProfile.Object,
                mockUrlService.Object,
                mockMail.Object,
                mockNotification.Object);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            return controller;
        }
    }
}
