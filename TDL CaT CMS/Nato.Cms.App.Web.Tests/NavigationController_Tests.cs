using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using Moq;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;
using System.Web.Mvc;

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
    }
}
