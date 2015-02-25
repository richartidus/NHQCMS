using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;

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
            var controller = new NavigationController(mockMembershipService.Object, mockProfileService.Object, RepositoryFacadeMocker.MockFacade().Object);

            var result = controller.SideBar() as PartialViewResult;

            Assert.AreEqual("_SideBar", result.ViewName);
        }

        /// <summary>
        /// Ensure that Side bar view model returns NtdLip active when supplied with the TDL CaT group
        /// </summary>
        [TestMethod]
        public void NtdlipActiveTest()
        {
            var mockMembership = RepositoryFacadeMocker.MockMembershipService().Object;
            var mockProfile = new Mock<IProfileService>().Object;
            
            var mockFacade = SetUpRepositoryFacadeForNtdlipActiveTest();
            var controller = new NavigationController(mockMembership, mockProfile, mockFacade);
            controller.TempData.Add("SideBar_GroupId",3);
            var result = controller.SideBar();

            var model = result.Model as SideBarViewModel;

            Assert.IsNotNull(model);
            Assert.IsTrue(model.NtdlipActive);
        }

        /// <summary>
        /// Helper function for the Ntdlip active test
        /// </summary>
        /// <returns>New repository facade for test</returns>
        private RepositoryFacade SetUpRepositoryFacadeForNtdlipActiveTest()
        {
            Group sampleGroup = new Group(3, "TDL CaT")
            {
                DocumentPrefix = "TDL",
                GroupType = GroupType.CATLevel
            };
            var groupRepo = new Mock<IGroupRepository>();

            groupRepo.Setup(r => r.Get(sampleGroup.Id)).Returns(sampleGroup);

            var accRepo = new Mock<IAccountRepository>();
            Account account = new Account
            {
                Group = sampleGroup,
                Role = Account.Roles.Manager,
                User = RepositoryFacadeMocker.MockUserSetup().Object.Get(1),
                ApprovedByHoD = true,
                ApprovedByManager = true,
                Status = Account.AccountStatus.Activated
            };

            accRepo.Setup(a => a.Get(false)).Returns(new List<Account>
            {
                account
            });

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockFacade.GroupRepository = groupRepo.Object;
            mockFacade.AccountRepository = accRepo.Object;
            mockFacade.UserRepository = RepositoryFacadeMocker.MockUserSetup().Object;
            return mockFacade;
        }
    }
}
