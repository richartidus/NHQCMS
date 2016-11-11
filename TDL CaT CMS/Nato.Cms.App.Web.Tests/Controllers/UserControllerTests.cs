using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Tests for the user controller class.
    /// </summary>
    [TestClass]
    public class UserControllerTests
    {
        /// <summary>
        /// The name of the Update view.
        /// </summary>
        private const string UPDATE_VIEW_NAME = "Update";

        /// <summary>
        /// Makes sure the Update method returns the Update form if the ModelState contains errors.
        /// </summary>
        [TestMethod]
        public void UpdatePostAction_ModelStateError_Test()
        {
            var model = new UserDetailsViewModel(); // We need something to pass to the Update method.

            var controller = GetControllerWithMockRepos();
            controller.ModelState.AddModelError("TestError", "TestError");

            var result = controller.Update(model) as ViewResult;
            Assert.IsNotNull(result);
            Assert.AreEqual(result.ViewName, UPDATE_VIEW_NAME);
        }

        /// <summary>
        /// Makes sure the Update method returns the Update form if the model itself is invalid.
        /// </summary>
        [TestMethod]
        public void UpdatePostAction_InvalidModel_Test()
        {
            var model = new UserDetailsViewModel();

            var controller = GetControllerWithMockRepos();

            var result = controller.Update(model) as ViewResult;
            Assert.IsNotNull(result);
            Assert.AreEqual(result.ViewName, UPDATE_VIEW_NAME);
        }

        /// <summary>
        /// Gets a new User controller using mocked repos and services.
        /// </summary>
        /// <returns>User controller with mocked repos/servicess.</returns>
        private UserController GetControllerWithMockRepos()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockMailHandler = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();
            var mockSharePointService = new Mock<ISharePointWebService>();

            var userRepository = new Mock<GenericRepository<User>>();
            userRepository.Setup(a => a.Get(It.IsAny<int>()))
                .Returns(UserModels.GetValidUser());
            var mock = UnitOfWorkMocker.MockUnitOfWork();
            mock.RegisterMockRepository(userRepository.Object);
            mock.RegisterMockRepository(UnitOfWorkMocker.MockNatoWorkingStructureSetup().Object);

            var militaryRepository = new Mock<GenericRepository<MilitaryService>>();
            militaryRepository.Setup(repo => repo.Get(false))
                .Returns(new List<MilitaryService>() { new MilitaryService("Test Service", "TS", 1) });
            mock.RegisterMockRepository(militaryRepository.Object);
            var mockLogger = new Mock<ILogger>();

            var controller = new UserController(
                mockLogger.Object,
                mock.Object,
                mockMembershipService.Object,
                mockUrlService.Object,
                mockMailHandler.Object,
                mockSharePointService.Object);
            return controller;
        }
    }
}
