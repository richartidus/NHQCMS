using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.App.Web.Services;
using Moq;
using Nato.Cms.App.Web.Models;
using System.Web.Mvc;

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
        /// Gets a request access controller with mocked services to use during testing.
        /// </summary>
        /// <returns>RequestAccessController constructed with basic mocked facades and services.</returns>
        private RequestAccessController GetController()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();
            var controller = new RequestAccessController(RepositoryFacadeMocker.MockFacade().Object, mockMembershipService.Object, mockProfileService.Object);

            return controller;
        }
    }
}
