using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using Nato.Cms.Domain.Repositories;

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
        private const string UPDATE_VIEW_NAME = "Update";

        /// <summary>
        /// Make sure the Update get action returns the correct view.
        /// </summary>
        [TestMethod]
        public void UpdateGetAction_Test()
        {
            var controller = GetControllerWithMockRepos();
            var result = controller.Update(2) as ViewResult;
            Assert.IsNotNull(result);
            Assert.AreEqual(UPDATE_VIEW_NAME, result.ViewName);
        }

        /// <summary>
        /// Makes sure the Update method returns the Update form if the ModelState contains errors.
        /// </summary>
        [TestMethod]
        public void UpdatePostAction_ModelStateError_Test()
        {
            var model = new UserViewModel(); // We need something to pass to the Update method.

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
            var model = new UserViewModel();

            var controller = GetControllerWithMockRepos();

            var result = controller.Update(model) as ViewResult;
            Assert.IsNotNull(result);
            Assert.AreEqual(result.ViewName, UPDATE_VIEW_NAME);
        }

        // TODO: Reinstate this test when the SharePoint context can be fully mocked (update method calls SP to update email address).
        ///// <summary>
        ///// Makes sure the Update method redirects to the user details page on success.
        ///// </summary>
        // [TestMethod]
        // public void UpdatePostAction_ValidModel_Test()
        // {
        // var model = new UserViewModel
        // {
        // Id = 1,
        // LastName = "Bobbington",
        // FirstName = "Bob",
        // RankId = 1,
        // Organisation = "Bobs Organisation",
        // Position = "Some Amazing Job Title",
        // Phone = "12343434334",
        // NationId = 1,
        // Status = User.Statuses.Industry,
        // AddressLine1 = "NATO HQ",
        // AddressLine3 = "Boulevard Leopold III",
        // City = "Brussels",
        // ZipCode = "B-1110",
        // State = "Brussels",
        // CountryId = 1,
        // Email = "a@a.com"
        // };

        // var controller = GetControllerWithMockRepos();
        // var result = controller.Update(model) as RedirectToRouteResult;

        // Assert.IsNotNull(result);
        // Assert.AreEqual("Details", result.RouteValues["action"]);
        // Assert.AreEqual("User", result.RouteValues["controller"]);
        // Assert.AreEqual(model.Id, result.RouteValues["id"]);
        // }

        /// <summary>
        /// Gets a new User controller using mocked repos and services.
        /// </summary>
        /// <returns>User controller with mocked repos/servicess.</returns>
        private UserController GetControllerWithMockRepos()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();
            var mockMailHandler = new Mock<IMailHandler>();
            var mockUrlService = new Mock<IUrlService>();

            var userRepository = new Mock<GenericRepository<User>>();
            userRepository.Setup(a => a.Get(It.IsAny<int>()))
                .Returns(new Mock<User> { DefaultValue = DefaultValue.Mock }.Object);
            var mock = UnitOfWorkMocker.MockUnitOfWork();
            mock.RegisterMockRepository(userRepository.Object);

            var militaryRepository = new Mock<GenericRepository<MilitaryService>>();
            militaryRepository.Setup(repo => repo.Get(false))
                .Returns(new List<MilitaryService>() { new MilitaryService("Test Service", "TS", 1) });
            mock.RegisterMockRepository(militaryRepository.Object);
            var mockLogger = new Mock<ILogger>();

            var controller = new UserController(
                mockLogger.Object,
                mock.Object,
                mockMembershipService.Object,
                mockProfileService.Object,
                mockUrlService.Object,
                mockMailHandler.Object);
            return controller;
        }
    }
}
