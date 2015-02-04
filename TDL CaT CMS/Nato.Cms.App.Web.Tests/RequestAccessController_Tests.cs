using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.App.Web.Services;
using Moq;
using Nato.Cms.App.Web.Models;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using System.Data.Entity;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Data;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the Request Access controller.
    /// </summary>
    [TestClass]
    public class RequestAccessController_Tests
    {
        /// <summary>
        /// Makes sure that the Index Get action returns 
        /// </summary>
        [TestMethod]
        public void RequestAccessGetIndex_Test()
        {
            var controller = GetController();

            var result = controller.Index() as ViewResult;

            Assert.AreEqual("Index", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(RequestAccessViewModel));
        }

        /// <summary>
        /// Ensures that an access request is created when a valid view model is passed to the controller.
        /// </summary>
        [TestMethod]
        public void ValidRequestAccessViewModel_Test()
        {
            var controller = GetController();
            var model = new RequestAccessViewModel
            {
                Status       = User.Statuses.Industry,
                TitleId      = 1,
                LastName     = "Newman",
                FirstName    = "Ben",
                NationId     = 1,
                Organisation = "borwell Ltd.",
                GroupId      = 1,
                UserType     = Account.Roles.User,
                Position     = "Software Engineer",
                Email        = "Ben.Newman@borwell.com",
                Phone        = "441684377980",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                AddressLine3 = "Geraldine Road",
                City         = "Malvern",
                ZipCode      = "WR14 3SZ",
                CountryId    = 1
            };

            var result = controller.Index(model) as RedirectToRouteResult;

            Assert.AreEqual("User", result.RouteValues["controller"]);
            Assert.AreEqual("Login", result.RouteValues["action"]);
        }

        /// <summary>
        /// Ensures that the controller returns the request access form with errors if the ModelState contains a failed validation.
        /// </summary>
        [TestMethod]
        public void InvalidRequestAccessViewModel_Test()
        {
            var controller = GetController();
            controller.ModelState.AddModelError("TestError", "Test Error");
            var model = new RequestAccessViewModel();

            var result = controller.Index(model) as ViewResult;

            Assert.IsFalse(controller.ModelState.IsValid);
            Assert.AreEqual("Index", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(RequestAccessViewModel));
        }

        /// <summary>
        /// Makes sure that if all address lines are blank a model error is added and the form returned to the user.
        /// </summary>
        [TestMethod]
        public void MissingAddressReturnsModelError_Test()
        {
            var controller = GetController();
            var model = new RequestAccessViewModel
            {
                AddressLine1 = null,
                AddressLine2 = "",
                AddressLine3 = null
            };

            var viewResult = controller.Index(model) as ViewResult;

            Assert.IsFalse(controller.ModelState.IsValid);
            Assert.IsTrue(CheckModelStateContainsErrorMessage(controller.ModelState, "At least one address line is required."));
            Assert.AreEqual("Index", viewResult.ViewName);
            Assert.IsInstanceOfType(viewResult.Model, typeof(RequestAccessViewModel));
        }

        /// <summary>
        /// Checks to see if the passed error message exists in the passed model state.
        /// </summary>
        /// <param name="modelState">The model state to search for the error message in.</param>
        /// <param name="errorMessage">The error message to search for.</param>
        /// <returns>True if the model state contains the error, false otherwise.</returns>
        private bool CheckModelStateContainsErrorMessage(ModelStateDictionary modelState, string errorMessage)
        {
            foreach (var modelStateValue in modelState.Values)
            {
                foreach (var modelError in modelStateValue.Errors)
                {
                    if (modelError.ErrorMessage == errorMessage)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Checks to see if the passed key exists in the passed model state.
        /// </summary>
        /// <param name="modelState">The model state to search in.</param>
        /// <param name="key">The key to look for in the model state.</param>
        /// <returns>True if the key is in the model state, false otherwise.</returns>
        private bool CheckModelStateContainsErrorKey(ModelStateDictionary modelState, string key)
        {
            return modelState.Keys.Contains(key);
        }

        /// <summary>
        /// Gets a request access controller with mocked services to use during testing.
        /// </summary>
        /// <returns>RequestAccessController constructed with basic mocked facades and services.</returns>
        private RequestAccessController GetController()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();

            var mockFacade = RepositoryFacadeMocker.MockFacade();

            var mockUserRepo = RepositoryFacadeMocker.MockUserSetup();
            mockUserRepo.Setup(repo => repo.BeginTransaction()).Returns(new Mock<ITransaction>().Object);
            mockFacade.Object.UserRepository = mockUserRepo.Object;

            var controller = new RequestAccessController(mockFacade.Object, mockMembershipService.Object, mockProfileService.Object);

            return controller;
        }
    }
}
