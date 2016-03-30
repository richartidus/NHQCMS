using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;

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
            var participatingEntityRepo = default(Mock<GenericRepository<SupportStaff>>);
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
            var participatingEntityRepo = default(Mock<GenericRepository<SupportStaff>>);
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
            var participatingEntityRepo = default(Mock<GenericRepository<SupportStaff>>);
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);
            var dbUpdateException =
                SqlErrorHandler_Tests.GetExceptionWithSqlException((int)SqlErrorCode.UniqueIndexViolation);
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
        /// Ensures the Update action returns the correct view when the passed ID does exist.
        /// </summary>
        [TestMethod]
        public void SupportStaffUpdateGetExisting_Test()
        {
            var controller = GetSupportStaffControllerWithMocks();

            var result = controller.Update(1) as ViewResult;

            Assert.AreEqual("Update", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffViewModel));
        }

        /// <summary>
        /// Ensures the Update action returns an error view when the passed ID does not exist.
        /// </summary>
        [TestMethod]
        public void SupportStaffUpdateGetNonExistent_Test()
        {
            var participatingEntityRepo = default(Mock<GenericRepository<SupportStaff>>);
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);
            participatingEntityRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws(new EntityNotFoundException());

            var result = controller.Update(2) as HttpStatusCodeResult;

            Assert.AreEqual((int)HttpStatusCode.NotFound, result.StatusCode);
        }

        /// <summary>
        /// Ensures the Update action saves a valid model.
        /// </summary>
        [TestMethod]
        public void SupportStaffUpdatePostValid_Test()
        {
            var passedId = default(int);
            var expectedId = 1;

            var participatingEntityRepo = default(Mock<GenericRepository<SupportStaff>>);
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);
            participatingEntityRepo
                .Setup(repo => repo.Save(It.IsAny<SupportStaff>()))
                .Callback<SupportStaff>(passedParam => passedId = passedParam.Id);

            var supportStaff = new SupportStaffViewModel
            {
                Id = expectedId,
                Name = "Data Link Support Staff",
                Abbreviation = "DLSS"
            };

            var result = controller.Update(supportStaff) as RedirectToRouteResult;

            participatingEntityRepo.Verify(repo => repo.Save(It.IsAny<SupportStaff>()));
            Assert.AreEqual(expectedId, passedId);
            Assert.AreEqual("Index", result.RouteValues["action"]);
        }

        /// <summary>
        /// Ensures the Update action returns the update form if the model is invalid.
        /// </summary>
        [TestMethod]
        public void SupportStaffUpdatePostInvalid_Test()
        {
            var participatingEntityRepo = default(Mock<GenericRepository<SupportStaff>>);
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);
            var supportStaff = new SupportStaffViewModel();

            controller.ModelState.AddModelError(string.Empty, "Testing incorrect model state.");
            var result = controller.Update(supportStaff) as ViewResult;

            participatingEntityRepo.Verify(repo => repo.Save(It.IsAny<SupportStaff>()), Times.Never);
            Assert.AreEqual("Update", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffViewModel));
        }

        /// <summary>
        /// Ensures the Update action returns the update form if the save action throws a unique error.
        /// </summary>
        [TestMethod]
        public void SupportStaffUpdatePostUniqueException_Test()
        {
            var participatingEntityRepo = default(Mock<GenericRepository<SupportStaff>>);
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);
            var dbUpdateException =
                SqlErrorHandler_Tests.GetExceptionWithSqlException((int)SqlErrorCode.UniqueIndexViolation);
            participatingEntityRepo.Setup(repo => repo.Save(It.IsAny<SupportStaff>())).Throws(dbUpdateException);
            var supportStaff = new SupportStaffViewModel
            {
                Id = 1,
                Name = "Data Link Support Staff",
                Abbreviation = "DLSS"
            };

            var result = controller.Update(supportStaff) as ViewResult;

            Assert.AreEqual("Update", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffViewModel));
            Assert.IsTrue(result.ViewData.ModelState.Count > 0);
        }

        /// <summary>
        /// Gets the support staff controller with a mocked repository.
        /// </summary>
        /// <returns>Controller with mocked repositories.</returns>
        private SupportStaffController GetSupportStaffControllerWithMocks()
        {
            var repositoryMocker = UnitOfWorkMocker.MockUnitOfWork();
            repositoryMocker.RegisterMockRepository(UnitOfWorkMocker.MockSupportStaffSetup().Object);
            var controller = new SupportStaffController(
                MockObject.Get<ILogger>(),
                repositoryMocker.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            return controller;
        }

        /// <summary>
        /// Gets the support staff controller with a mocked repository.
        /// </summary>
        /// <param name="participatingRepo">The mock used for the participating entities repository.</param>
        /// <returns>Controller with mocked repositories.</returns>
        private SupportStaffController GetSupportStaffControllerWithMocks(
            out Mock<GenericRepository<SupportStaff>> participatingRepo)
        {
            var repositoryMocker = UnitOfWorkMocker.MockUnitOfWork();
            participatingRepo = UnitOfWorkMocker.MockSupportStaffSetup();

            repositoryMocker.RegisterMockRepository(participatingRepo.Object);
            var controller = new SupportStaffController(
                MockObject.Get<ILogger>(),
                repositoryMocker.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            return controller;
        }
    }
}
