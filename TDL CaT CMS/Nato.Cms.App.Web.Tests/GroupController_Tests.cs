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

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the Group controller.
    /// </summary>
    [TestClass]
    public class GroupController_Tests
    {
        /// <summary>
        /// Makes sure the Join action returns the correct view and model when no ID is passed to it.
        /// </summary>
        [TestMethod]
        public void GetJoinView_NoId_Test()
        {
            var controller = GetGroupController();

            var result = controller.Join() as ViewResult;

            Assert.AreEqual("JoinList", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable<JoinGroupViewModel>));
        }

        /// <summary>
        /// Makes sure the Join action returns the correct view and model when a group ID is passed to it.
        /// </summary>
        [TestMethod]
        public void GetJoinView_WithId_Test()
        {
            var controller = GetGroupController();

            var result = controller.Join(1) as ViewResult;

            Assert.AreEqual("JoinRequest", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(JoinGroupViewModel));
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
