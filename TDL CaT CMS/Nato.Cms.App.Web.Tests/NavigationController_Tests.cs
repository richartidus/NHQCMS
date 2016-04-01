using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the Navigation controller.
    /// </summary>
    [TestClass]
    public class NavigationController_Tests
    {
        /// <summary>
        /// Ensures the SideBar action returns a partial view containing the sidebar.
        /// </summary>
        [TestMethod]
        public void SideBar_Test()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();
            var controller = new NavigationController(
                MockObject.Get<ILogger>(),
                UnitOfWorkMocker.MockUnitOfWork().Object,
                mockMembershipService.Object,
                mockProfileService.Object);

            var result = controller.SideBar() as PartialViewResult;

            Assert.AreEqual("_CapabilityTeamSideBar", result.ViewName);
        }

        /// <summary>
        /// Ensure that Side bar view model returns NtdLip active when supplied with the TDL CaT group
        /// </summary>
        [TestMethod]
        public void NtdlipActiveTest()
        {
            var mockMembership = UnitOfWorkMocker.MockMembershipService().Object;
            var mockProfile = new Mock<IProfileService>().Object;

            var mockFacade = SetUpRepositoryFacadeForNtdlipActiveTest();
            var controller = new NavigationController(
                MockObject.Get<ILogger>(),
                mockFacade,
                mockMembership,
                mockProfile);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            controller.TempData.Add("SideBar_GroupId", 3);
            var result = controller.SideBar();

            var model = result.Model as SideBarViewModel;

            Assert.IsNotNull(model);
            Assert.IsTrue(model.NtdlipActive);
        }

        /// <summary>
        /// Helper function for the Ntdlip active test
        /// </summary>
        /// <returns>New repository facade for test</returns>
        private UnitOfWork SetUpRepositoryFacadeForNtdlipActiveTest()
        {
            CapabilityTeam sampleGroup = new CapabilityTeam("TDL CaT", 3)
            {
                DocumentPrefix = "TDL",
                GroupType = GroupType.CATLevel,
                Accounts = new[] { AccountModels.GetValidAccount() }
            };
            var groupRepo = new Mock<GenericRepository<Group>>();

            groupRepo.Setup(r => r.Get(sampleGroup.Id)).Returns(sampleGroup);

            Account account = new Account
            {
                Group = sampleGroup,
                Role = Role.GroupManager,
                User = UnitOfWorkMocker.MockUserSetup().Object.Get(1),
                Approved = true,
                Activated = true,
                Status = Account.AccountStatus.Activated
            };
            var accRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(
                    new List<Account> { account });

            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockUnitOfWork.RegisterMockRepository(groupRepo.Object)
                .RegisterMockRepository(accRepo.Object)
                .RegisterMockRepository(UnitOfWorkMocker.MockUserSetup(account).Object);

            return mockUnitOfWork.Object;
        }
    }
}
