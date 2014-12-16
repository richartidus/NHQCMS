using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Controllers;
using Moq;
using Nato.Cms.App.Web.Services;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the user controller class.
    /// </summary>
    [TestClass]
    public class UserController_Tests
    {
        /// <summary>
        /// Makes sure the Update method returns the Update form if the ModelState contains errors.
        /// </summary>
        [TestMethod]
        public void UpdatePostAction_ModelStateError_Test()
        {
            const string UPDATE_VIEW_NAME = "Update";

            var model = new UserViewModel();

            var controller = GetControllerWithMockRepos();

            controller.ModelState.AddModelError("TestError", "TestError");

            var result = controller.Update(model) as ViewResult;
            Assert.AreEqual(result.ViewName, UPDATE_VIEW_NAME);
        }

        /// <summary>
        /// Gets a new User controller using mocked repos and services.
        /// </summary>
        /// <returns>User controller with mocked repos/servicess.</returns>
        private UserController GetControllerWithMockRepos()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();

            var controller = new UserController(RepositoryFacadeMocker.MockFacade().Object, mockMembershipService.Object, mockProfileService.Object);
            return controller;
        }
    }
}
