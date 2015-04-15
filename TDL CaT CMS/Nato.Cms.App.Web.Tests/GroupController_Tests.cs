using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using Moq;
using Nato.Cms.App.Web.Services;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using System.Collections.Generic;
using System.Web.Security;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Models.Domain;

using Nato.Cms.Data;
using Nato.Cms.App.Web.Users;

using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;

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
                UserType = Account.Roles.User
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
                UserType = Account.Roles.User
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
            var mockMembershipService = GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockUrlService = new Mock<IUrlService>();
            var mockMail = new Mock<IMailHandler>();

            mockRepository.RegisterMockRepository(GetMockGroupRepoWithGroup(false).Object);
            mockRepository.RegisterMockRepository(GetMockUserRepoWithUser().Object);

            var mockAccountRepo = GetMockAccountRepoWithAccountAndCallback();
            mockRepository.RegisterMockRepository(mockAccountRepo.Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(mockLogger.Object, mockRepository.Object, mockMembershipService.Object, mockProfile.Object, mockUrlService.Object, mockMail.Object);

            var viewModel = new RequestAccountViewModel
            {
                GroupId = 1,
                UserType = Account.Roles.User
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
            var mockMembershipService = GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            mockRepository.RegisterMockRepository(GetMockGroupRepoWithGroup(false).Object);
            mockRepository.RegisterMockRepository(GetMockUserRepoWithUser().Object);

            var mockAccountRepo = GetMockAccountRepoWithAccountAndCallback();
            mockRepository.RegisterMockRepository(mockAccountRepo.Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(mockLogger.Object, mockRepository.Object, mockMembershipService.Object, mockProfile.Object, mockUrlService.Object, mockMail.Object);

            var viewModel = new RequestAccountViewModel
            {
                GroupId = 1,
                UserType = Account.Roles.HeadOfDelegation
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
            mockAccountRepo.Setup(repo => repo.Save(It.IsAny<Account>())).Callback((Account account) =>
            {
                Assert.AreEqual(GetMockGroup().Id, account.Group.Id);
                Assert.AreEqual(GetMockUser().Id, account.User.Id);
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
            var mockMembershipService = GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            mockRepository.RegisterMockRepository(GetGroupRepoWithNoGroup().Object);
            mockRepository.RegisterMockRepository(GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(mockLogger.Object, mockRepository.Object, mockMembershipService.Object, mockProfile.Object, mockUrlService.Object, mockMail.Object);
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
            var mockMembershipService = GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            mockRepository.RegisterMockRepository(GetMockGroupRepoWithGroup(true).Object);
            mockRepository.RegisterMockRepository(GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(mockLogger.Object, mockRepository.Object, mockMembershipService.Object, mockProfile.Object, mockUrlService.Object, mockMail.Object);
            return controller;
        }

        /// <summary>
        /// Gets a group controller using mocked repositories/services.
        /// </summary>
        /// <returns>Group controller with mocked constructor args.</returns>
        private GroupController GetGroupController()
        {
            var mockRepository = UnitOfWorkMocker.MockUnitOfWork();
            var mockMembershipService = GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockMail = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            mockRepository.RegisterMockRepository(GetMockGroupRepoWithGroup(false).Object);
            mockRepository.RegisterMockRepository(GetMockUserRepoWithUser().Object);

            var mockLogger = new Mock<ILogger>();

            var controller = new GroupController(mockLogger.Object, mockRepository.Object, mockMembershipService.Object, mockProfile.Object, mockUrlService.Object, mockMail.Object);
            return controller;
        }

        /// <summary>
        /// Gets a mock group repository with a mocked group in it.
        /// </summary>
        /// <param name="includeUserInGroup">Whether the mock group should include a mock account.</param>
        /// <returns>Mock group repository containing a mocked group.</returns>
        private Mock<GenericRepository<Group>> GetMockGroupRepoWithGroup(bool includeUserInGroup)
        {
            var mockGroup = GetMockGroup();
            if (includeUserInGroup)
            {
                mockGroup.Accounts.Add(GetMockAccount());
            }

            var mockGroupRepo = new Mock<GenericRepository<Group>> { DefaultValue = DefaultValue.Mock };
            mockGroupRepo.Setup(groupRepo => groupRepo.Get(1)).Returns(mockGroup);

            return mockGroupRepo;
        }

        /// <summary>
        /// Gets a mock user repository with a mock user in it.
        /// </summary>
        /// <returns>Mock of a UserRepository with a user in it.</returns>
        private Mock<GenericRepository<User>> GetMockUserRepoWithUser()
        {
            var mockUserRepo = new Mock<GenericRepository<User>> { DefaultValue = DefaultValue.Mock };
            mockUserRepo.Setup(userRepo => userRepo.Get(false)).Returns(new List<User> { GetMockUser() });

            return mockUserRepo;
        }

        /// <summary>
        /// GUID to use for the mock users.
        /// </summary>
        private const string MOCK_USER_GUID = "12341234-1234-1234-1234-123412341234";

        /// <summary>
        /// Gets a mock NATO rank or title.
        /// </summary>
        /// <returns>Mock title for Mr.</returns>
        private NatoRankTitle GetMockNatoRankTitle()
        {
            var mockNatoRankTitle = new NatoRankTitle("Mr", 1)
            {
                RankOrTitle = NatoRankTitle.RankTitle.Title
            };

            return mockNatoRankTitle;
        }

        /// <summary>
        /// Gets a mock community.
        /// </summary>
        /// <returns>Mock community for NATO Full.</returns>
        private Community GetMockCommunity()
        {
            var mockCommunity = new Community("NATO Full", 1);
            
            return mockCommunity;
        }

        /// <summary>
        /// Gets a mock nation.
        /// </summary>
        /// <returns>Mock nation for the United Kingdom.</returns>
        private Nation GetMockNation()
        {
            var mockNation = new Nation("United Kingdom", 1)
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "UK",
                Community = GetMockCommunity()
            };

            return mockNation;
        }

        /// <summary>
        /// Gets a mock user.
        /// </summary>
        /// <returns>Mock user with same ASP GUID as the mock membership user.</returns>
        private User GetMockUser()
        {
            var mockUser = new User(1)
            {
                LastName = "Smith",
                FirstName = "John",
                NatoRankTitle = GetMockNatoRankTitle(),
                Nationality = GetMockNation(),
                Status = User.Statuses.Industry,
                Email = "john@smith.com",
                AspNetMembershipId = new Guid(MOCK_USER_GUID),
                AddressLine2 = "1A",
                AddressLine3 = "Main Street",
                City = "Johnsville",
                State = "Johnshire",
                ZipCode = "AB12 3CD",
                Country = GetMockNation()
            };

            return mockUser;
        }

        /// <summary>
        /// Gets a mock account.
        /// </summary>
        /// <returns>Mock account for a mock user.</returns>
        private Account GetMockAccount()
        {
            var mockAccount = new Account(1)
            {
                User = GetMockUser(),
                Approved = true,
                Activated = true
            };

            var mockGroup = GetMockGroup();
            mockGroup.Accounts.Add(mockAccount);
            mockAccount.Group = mockGroup;

            return mockAccount;
        }

        /// <summary>
        /// Gets a mock group.
        /// </summary>
        /// <returns>Mocked group for TDL CaT.</returns>
        private Group GetMockGroup()
        {
            var mockGroup = new Group(1, "TDL CaT")
            {
                Accounts = new List<Account>()
            };

            return mockGroup;
        }

        /// <summary>
        /// Gets a mocked membership user.
        /// </summary>
        /// <returns>Mock membership user.</returns>
        private MembershipUser GetMockMembershipUser()
        {
            var mockMembershipUser = new Mock<MembershipUser> { DefaultValue = DefaultValue.Mock };
            mockMembershipUser.Setup(user => user.ProviderUserKey).Returns(MOCK_USER_GUID);

            return mockMembershipUser.Object;
        }

        /// <summary>
        /// Gets a mock membership service with a mock user.
        /// </summary>
        /// <returns>Gets a mock membership service with a mock current user in it.</returns>
        private Mock<IMembershipService> GetMockMembershipService()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            mockMembershipService.Setup(membership => membership.GetUser()).Returns(GetMockMembershipUser());

            return mockMembershipService;
        }
    }
}
