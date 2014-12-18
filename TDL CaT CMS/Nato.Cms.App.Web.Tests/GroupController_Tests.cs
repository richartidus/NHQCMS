using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using Moq;
using Nato.Cms.App.Web.Services;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using System.Collections.Generic;
using System.Web.Security;
using Nato.Cms.Models.Domain;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data;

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
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable<JoinGroupViewModel>));
        }
        
        /// <summary>
        /// Makes sure the Join action returns the correct view and model when a group ID is passed to it.
        /// </summary>
        [TestMethod]
        public void GetJoinView_Test()
        {
            var controller = GetGroupController();

            var result = controller.Join(1) as ViewResult;

            Assert.AreEqual("JoinRequest", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(JoinGroupViewModel));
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
            var mockRepository = RepositoryFacadeMocker.MockFacade();
            var mockMembershipService = GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();

            var mockGroupRepo = new Mock<IGroupRepository> { DefaultValue = DefaultValue.Mock };
            mockGroupRepo.Setup(repo => repo.Get(false)).Returns(new List<Group>());
            mockGroupRepo.Setup(r => r.Get((int)1)).Throws<EntityNotFoundException>();
            mockRepository.Object.GroupRepository = mockGroupRepo.Object;

            var controller = new GroupController(mockRepository.Object, mockMembershipService.Object, mockProfile.Object);
            return controller;
        }

        private GroupController GetGroupControllerWithExistingAccountForCurrentUser()
        {
            var mockRepository = RepositoryFacadeMocker.MockFacade();
            var mockMembershipService = GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();

            var mockGroup = GetMockGroup();
            mockGroup.Accounts.Add(GetMockAccount());
            var mockGroupRepo = new Mock<IGroupRepository> { DefaultValue = DefaultValue.Mock };
            mockGroupRepo.Setup(groupRepo => groupRepo.Get(1)).Returns(mockGroup);
            mockRepository.Object.GroupRepository = mockGroupRepo.Object;

            var mockUserRepo = new Mock<IUserRepository> { DefaultValue = DefaultValue.Mock };
            mockUserRepo.Setup(userRepo => userRepo.Get(false)).Returns(new List<User> { GetMockUser() });
            mockRepository.Object.UserRepository = mockUserRepo.Object;

            var controller = new GroupController(mockRepository.Object, mockMembershipService.Object, mockProfile.Object);
            return controller;
        }

        private NatoRankTitle GetMockNatoRankTitle()
        {
            var mockNatoRankTitle = new NatoRankTitle("Mr", 1)
            {
                RankOrTitle = NatoRankTitle.RankTitle.Title
            };

            return mockNatoRankTitle;
        }

        private Community GetMockCommunity()
        {
            var mockCommunity = new Community("NATO Full", 1);
            
            return mockCommunity;
        }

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
                AspNetMembershipId = new Guid("12341234-1234-1234-1234-123412341234"),
                HouseNo = "1A",
                Street = "Main Street",
                City = "Johnsville",
                State = "Johnshire",
                ZipCode = "AB12 3CD",
                Country = GetMockNation()
            };

            return mockUser;
        }

        private Account GetMockAccount()
        {
            var mockAccount = new Account(1)
            {
                User = GetMockUser(),
                ApprovedByHoD = true,
                ApprovedByManager = true
            };

            var mockGroup = GetMockGroup();
            mockGroup.Accounts.Add(mockAccount);
            mockAccount.Group = mockGroup;

            return mockAccount;
        }

        private Group GetMockGroup()
        {
            var mockGroup = new Group(1, "TDL CaT")
            {
                Accounts = new List<Account>()
            };

            return mockGroup;
        }

        /// <summary>
        /// Gets a group controller using mocked repositories/services.
        /// </summary>
        /// <returns>Group controller with mocked constructor args.</returns>
        private GroupController GetGroupController()
        {
            var mockRepository = RepositoryFacadeMocker.MockFacade();
            var mockMembershipService = GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();

            var mockGroup = new Mock<Group>{DefaultValue = DefaultValue.Mock};
            mockGroup.Object.Name = "Test group";
            var mockGroupRepo = new Mock<IGroupRepository> { DefaultValue = DefaultValue.Mock };
            mockGroupRepo.Setup(repo => repo.Get(false)).Returns(new List<Group> { mockGroup.Object });
            mockRepository.Object.GroupRepository = mockGroupRepo.Object;

            var mockAccount = new Mock<Account> { DefaultValue = DefaultValue.Mock };
            mockAccount.Object.Group = mockGroup.Object;

            var controller = new GroupController(mockRepository.Object, mockMembershipService.Object, mockProfile.Object);
            return controller;
        }

        /// <summary>
        /// Gets a mock membership service with a mock user.
        /// </summary>
        /// <returns></returns>
        private Mock<IMembershipService> GetMockMembershipService()
        {
            var mockMembershipUser = new Mock<MembershipUser> { DefaultValue = DefaultValue.Mock };
            mockMembershipUser.Setup(user => user.ProviderUserKey).Returns("12341234-1234-1234-1234-123412341234");

            var mockMembershipService = new Mock<IMembershipService>();
            mockMembershipService.Setup(membership => membership.GetUser()).Returns(mockMembershipUser.Object);

            return mockMembershipService;
        }
    }
}
