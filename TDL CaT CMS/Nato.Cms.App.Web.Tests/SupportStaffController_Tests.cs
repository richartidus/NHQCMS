using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using Nato.Cms.App.Web.Models;
using Moq;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Tests;
using Nato.Cms.Data;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;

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
        /// Ensures the New action saves and redirects to index when a valid model is passed through.
        /// </summary>
        [TestMethod]
        public void SupportStaffNewPostValid_Test()
        {
            var participatingEntityRepo = default(Mock<IParticipatingEntityRepository>);
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);

            var supportStaff = new SupportStaffViewModel
            {
                Name = "Data Link Support Staff",
                Abbreviation = "DLSS"
            };

            var result = controller.New(supportStaff) as RedirectToRouteResult;

            participatingEntityRepo.Verify(repo => repo.Save(It.IsAny<SupportStaff>()));
            Assert.AreEqual("Index", result.RouteValues["action"]);
        }

        /// <summary>
        /// Ensures the New action returns the new form if the model is invalid.
        /// </summary>
        [TestMethod]
        public void SupportStaffNewPostInvalid_Test()
        {
            var participatingEntityRepo = default(Mock<IParticipatingEntityRepository>);
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);
            var supportStaff = new SupportStaffViewModel();

            controller.ModelState.AddModelError(string.Empty, "Testing incorrect model state.");
            var result = controller.New(supportStaff) as ViewResult;

            participatingEntityRepo.Verify(repo => repo.Save(It.IsAny<SupportStaff>()), Times.Never);
            Assert.AreEqual("New", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffViewModel));
        }

        /// <summary>
        /// Ensures the New action returns the new form if the save action throws a unique error.
        /// </summary>
        [TestMethod]
        public void SupportStaffNewPostUniqueException_Test()
        {
            var participatingEntityRepo = default(Mock<IParticipatingEntityRepository>);
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);
            var dbUpdateException = SqlErrorHandler_Tests.GetExceptionWithSqlException((int)SqlErrorCode.UniqueIndexViolation);
            participatingEntityRepo.Setup(repo => repo.Save(It.IsAny<SupportStaff>())).Throws(dbUpdateException);
            var supportStaff = new SupportStaffViewModel
            {
                Name = "Data Link Support Staff",
                Abbreviation = "DLSS"
            };

            var result = controller.New(supportStaff) as ViewResult;

            Assert.AreEqual("New", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffViewModel));
            Assert.IsTrue(result.ViewData.ModelState.Count > 0);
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

        /// <summary>
        /// Gets the support staff controller with a mocked repository.
        /// </summary>
        /// <param name="participatingRepo">The mock used for the participating entities repository.</param>
        /// <returns>Controller with mocked repositories.</returns>
        private SupportStaffController GetSupportStaffControllerWithMocks(out Mock<IParticipatingEntityRepository> participatingRepo)
        {
            var repositoryMocker = RepositoryFacadeMocker.MockFacade();
            participatingRepo = RepositoryFacadeMocker.MockSupportStaffSetup();

            repositoryMocker.Object.ParticipatingEntityRepository = participatingRepo.Object;
            var controller = new SupportStaffController(repositoryMocker.Object);

            return controller;
        }
    }
}
