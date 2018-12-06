using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.SupportStaffs;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Tests for the SupportStaff controller.
    /// </summary>
    [TestClass]
    public class SupportStaffControllerTests
    {
        /// <summary>
        /// Make sure the index view is correctly loaded.
        /// </summary>
        [TestMethod]
        public void SupportStaffIndex_Test()
        {

            var controller = GetSupportStaffControllerWithMocks();

            var result = controller.Index() as ViewResult;

            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffViewModel));
        }

        /// <summary>
        /// Ensures the New page is loaded correctly for GET requests.
        /// </summary>
        [TestMethod]
        public void SupportStaffNewGet_Test()
        {
            var controller = GetSupportStaffControllerWithMocks();

            var result = controller.New() as ViewResult;

            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffItemViewModel));
        }

        /// <summary>
        /// Ensures the New action saves and redirects to index when a valid model is passed through.
        /// </summary>
        [TestMethod]
        public void SupportStaffNewPostValid_Test()
        {
            var participatingEntityRepo = RepositoryMockingHelpers.GetEmptyMockedRepository<GenericRepository<SupportStaff>, SupportStaff>();
            var controller = GetSupportStaffControllerWithMocks(out participatingEntityRepo);

            var supportStaff = new SupportStaffItemViewModel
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
            var supportStaff = new SupportStaffItemViewModel();

            controller.ModelState.AddModelError(string.Empty, "Testing incorrect model state.");
            var result = controller.New(supportStaff) as ViewResult;

            participatingEntityRepo.Verify(repo => repo.Save(It.IsAny<SupportStaff>()), Times.Never);
            Assert.AreEqual("New", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffItemViewModel));
        }

        /// <summary>
        /// Ensures the Update action returns the correct view when the passed ID does exist.
        /// </summary>
        [TestMethod]
        public void SupportStaffUpdateGetExisting_Test()
        {
            var controller = GetSupportStaffControllerWithMocks();

            var result = controller.Update(1) as ViewResult;

            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffItemViewModel));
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

            try
            {
                var result = controller.Update(2) as HttpStatusCodeResult;
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException exception)
            {
                // Expected
            }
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

            var supportStaff = new SupportStaffItemViewModel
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
            var supportStaff = new SupportStaffItemViewModel();

            controller.ModelState.AddModelError(string.Empty, "Testing incorrect model state.");
            var result = controller.Update(supportStaff) as ViewResult;

            participatingEntityRepo.Verify(repo => repo.Save(It.IsAny<SupportStaff>()), Times.Never);

            Assert.IsInstanceOfType(result.Model, typeof(SupportStaffItemViewModel));
        }

        /// <summary>
        /// Gets the support staff controller with a mocked repository.
        /// </summary>
        /// <returns>Controller with mocked repositories.</returns>
        private SupportStaffController GetSupportStaffControllerWithMocks()
        {
            var userRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User>
                {
                    UserModels.GetValidUser()
                });
            var repositoryMocker = UnitOfWorkMocker.MockUnitOfWork();
            repositoryMocker.RegisterMockRepository(UnitOfWorkMocker.MockSupportStaffSetup().Object);
            repositoryMocker.RegisterMockRepository(userRepo.Object);
            var controller = new SupportStaffController(
                MockObject.Get<ILogger>(),
                repositoryMocker.Object,
                MockObject.Get<ISharePointWebService>(),
                MockObject.Get<PermissionChecker>());
            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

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
                MockObject.Get<ISharePointWebService>(),
                MockObject.Get<PermissionChecker>());

            return controller;
        }
    }
}
