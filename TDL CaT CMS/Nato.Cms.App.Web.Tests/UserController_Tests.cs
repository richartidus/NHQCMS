using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Controllers;
using Moq;
using Nato.Cms.App.Web.Services;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using Nato.Cms.Data.Repositories;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the user controller class.
    /// </summary>
    [TestClass]
    public class UserController_Tests
    {
        /// <summary>
        /// The name of the Update view.
        /// </summary>
        const string UPDATE_VIEW_NAME = "Update";

        /// <summary>
        /// Makes sure the Update method returns the Update form if the ModelState contains errors.
        /// </summary>
        [TestMethod]
        public void UpdatePostAction_ModelStateError_Test()
        {
            var model = new UserViewModel(); //We need something to pass to the Update method.

            var controller = GetControllerWithMockRepos();
            controller.ModelState.AddModelError("TestError", "TestError");

            var result = controller.Update(model) as ViewResult;
            Assert.AreEqual(result.ViewName, UPDATE_VIEW_NAME);
        }

        /// <summary>
        /// Makes sure the Update method returns the Update form if the model itself is invalid.
        /// </summary>
        [TestMethod]
        public void UpdatePostAction_InvalidModel_Test()
        {
            var model = new UserViewModel();

            var controller = GetControllerWithMockRepos();

            var result = controller.Update(model) as ViewResult;
            Assert.AreEqual(result.ViewName, UPDATE_VIEW_NAME);
        }

        /// <summary>
        /// Makes sure the Update method redirects to the user details page on success.
        /// </summary>
        [TestMethod]
        public void UpdatePostAction_ValidModel_Test()
        {
            var model = new UserViewModel
            {
                Id = 1,
                LastName = "Bobbington",
                FirstName = "Bob",
                RankId = 1,
                Organisation = "Bobs Organisation",
                Position = "Some Amazing Job Title",
                Phone = "12343434334",
                NationId = 1,
                Status = User.Statuses.Industry,
                AdditionalAddressInfo = "NATO HQ",
                Street = "Boulevard Leopold III",
                City = "Brussels",
                ZipCode = "B-1110",
                State = "Brussels",
                CountryId = 1,
                Email = "a@a.com"
            };

            var controller = GetControllerWithMockRepos();
            var result = controller.Update(model) as RedirectToRouteResult;

            Assert.AreEqual("Details", result.RouteValues["action"]);
            Assert.AreEqual("User", result.RouteValues["controller"]);
            Assert.AreEqual(model.Id, result.RouteValues["id"]);
        }

        /// <summary>
        /// Gets a new User controller using mocked repos and services.
        /// </summary>
        /// <returns>User controller with mocked repos/servicess.</returns>
        private UserController GetControllerWithMockRepos()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();

            var userRepository = new Mock<IUserRepository>();
            userRepository.Setup(a => a.Get(It.IsAny<int>())).Returns(new User());
            var mock = RepositoryFacadeMocker.MockFacade();
            mock.Object.UserRepository = userRepository.Object;

            var controller = new UserController(mock.Object, mockMembershipService.Object, mockProfileService.Object);
            return controller;
        }
    }
}
