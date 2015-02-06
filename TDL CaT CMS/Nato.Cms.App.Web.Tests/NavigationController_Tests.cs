using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;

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

        [TestMethod]
        public void NtdlipActiveTest()
        {
            var mockMembership = RepositoryFacadeMocker.MockMembershipService().Object;
            var mockProfile = new Mock<IProfileService>().Object;
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockFacade.GroupRepository = RepositoryFacadeMocker.MockGroupSetup().Object;
            mockFacade.AccountRepository = RepositoryFacadeMocker.MockAccountSetup().Object;
            mockFacade.UserRepository = RepositoryFacadeMocker.MockUserSetup().Object;
            var controller = new NavigationController(mockMembership, mockProfile, mockFacade);
            controller.TempData.Add("SideBar_GroupId",1);
            var result = controller.SideBar();

            var model = result.Model as SideBarViewModel;

            Assert.IsNotNull(model);
            Assert.IsTrue(model.NtdlipActive);
        }
    }
}
