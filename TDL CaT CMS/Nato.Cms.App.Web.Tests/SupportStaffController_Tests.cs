using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the SupportStaff controller.
    /// </summary>
    [TestClass]
    public class SupportStaffController_Tests
    {
        /// <summary>
        /// Make sure the index view is correctly loaded.
        /// </summary>
        [TestMethod]
        public void SupportStaffIndex_Test()
        {
            var controller = GetSupportStaffControllerWithMocks();

            var result = controller.Index() as ViewResult;

            Assert.AreEqual("Index", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(IEnumerable<SupportStaff>));
        }

        /// <summary>
        /// Ensures the New page is loaded correctly for GET requests.
        /// </summary>
        [TestMethod]
        public void SupportStaffNewGet_Test()
        {
            var controller = GetSupportStaffControllerWithMocks();

            var result = controller.New() as ViewResult;

            Assert.AreEqual("New", result.ViewName);
        }

        /// <summary>
        /// Gets the support staff controller with a mocked repository.
        /// </summary>
        /// <returns>Controller with mocked repositories.</returns>
        private SupportStaffController GetSupportStaffControllerWithMocks()
        {
            var repositoryMocker = RepositoryFacadeMocker.MockFacade();
            var controller = new SupportStaffController(repositoryMocker.Object);

            return controller;
        }
    }
}
