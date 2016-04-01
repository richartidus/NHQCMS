using System.Net;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.NTDLIP.Controllers;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.App.Web.Tests.TestShared;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the <see cref="PlatformController"/> class.
    /// </summary>
    [TestClass]
    public class PlatformDetailsViewTests
    {
        /// <summary>
        /// Mock <see cref="UnitOfWork"/> for testing purposes.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// The <see cref="Platform"/> controller for testing purposes.
        /// </summary>
        private PlatformController _controller;

        /// <summary>
        /// Setup mock objects needed for each test.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _mockUnitOfWork = MockPermissionObjectsHelper.GetMockUnitOfWork();
            _mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockPlatformSetup().Object);
            _mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockDocumentOwnerSetup().Object);

            var mockMembershipService = UserMocks.GetMockMembershipService();
            _controller = new PlatformController(
                MockObject.Get<ILogger>(),
                _mockUnitOfWork.Object,
                mockMembershipService.Object,
                MockObject.Get<IProfileService>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref _controller);
        }

        /// <summary>
        /// Test that requesting a platform that does not exist returns a HTTP Not found
        /// </summary>
        [TestMethod]
        public void PlatformNotExist()
        {
            var result = _controller.ViewDetails(40000) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)result.StatusCode);
        }

        /// <summary>
        /// Test that viewing a Platform returns a view and a model.
        /// </summary>
        [TestMethod]
        public void PlatformExists()
        {
            var platController = GetPlatformController();
            var result = platController.ViewDetails(1) as PartialViewResult;
            Assert.IsNotNull(result);
            var model = result.Model as PlatformDetailsViewModel;
            Assert.IsNotNull(model);
        }

        /// <summary>
        /// Check that a platform is loaded with the correct data
        /// </summary>
        [TestMethod]
        public void PlatformExistWithData()
        {
            var platController = GetPlatformController();
            var result = platController.ViewDetails(1) as PartialViewResult;
            Assert.IsNotNull(result);
            var model = result.Model as PlatformDetailsViewModel;
            Assert.IsNotNull(model);
            var expectedPlatform = _mockUnitOfWork.Object.GetRepository<Platform>().Get(1);

            AssertDataDisplayedIsCorrect(expectedPlatform, model);
        }

        /// <summary>
        /// Test that a platform cannot have a null role
        /// </summary>
        [TestMethod]
        public void PlatformNullRole()
        {
            var platController = GetPlatformController();
            var expectedPlatform = _mockUnitOfWork.Object.GetRepository<Platform>().Get(1);
            _mockUnitOfWork.Object.GetRepository<Platform>().Get(1).Role = null;
            var result = platController.ViewDetails(1) as PartialViewResult;
            expectedPlatform.Role = new PlatformRole(string.Empty, 1);
            var model = result.Model as PlatformDetailsViewModel;
            Assert.AreEqual(expectedPlatform.Role.Name, model.RoleName);
        }

        /// <summary>
        /// Test that a plat form can have a null retirement date, with the expected behaviour being that the retirement year
        /// is provided a null value.
        /// </summary>
        [TestMethod]
        public void PlatformNullRetirementDate()
        {
            var expectedPlatform = _mockUnitOfWork.Object.GetRepository<Platform>().Get(1);
            expectedPlatform.RetirementDate = null;
            _mockUnitOfWork.Object.GetRepository<Platform>().Get(1).RetirementDate = null;

            var result = _controller.ViewDetails(1) as PartialViewResult;
            var model = result.Model as PlatformDetailsViewModel;
            AssertDataDisplayedIsCorrect(expectedPlatform, model);
        }

        /// <summary>
        /// Test that expected model data is being reflected within the model
        /// </summary>
        /// <param name="expectedPlatform">Platform expected</param>
        /// <param name="model">Model to compare against.</param>
        private void AssertDataDisplayedIsCorrect(Platform expectedPlatform, PlatformDetailsViewModel model)
        {
            Assert.AreEqual(expectedPlatform.Name, model.Name);
            Assert.AreEqual(expectedPlatform.Owner.Name, model.Nation);
            Assert.AreEqual(expectedPlatform.Service.Name, model.Service);
            Assert.AreEqual(expectedPlatform.Version, model.Version);
            Assert.AreEqual(expectedPlatform.Role.Name, model.RoleName);
            Assert.AreEqual(expectedPlatform.Comment, model.Comment);
            if (expectedPlatform.RetirementDate == null)
            {
                Assert.AreEqual(0, model.RetirementYear);
            }
            else
            {
                Assert.AreEqual(expectedPlatform.RetirementDate.Value.Year.ToString(), model.RetirementYear);
            }

            Assert.AreEqual(expectedPlatform.SourceReleaseDate.Year.ToString(), model.SourceReleaseDate.ToString());
        }

        private PlatformController GetPlatformController()
        {
            var mockMembershipService = MockPermissionObjectsHelper.GetMockMembershipService();
            var mockProfile = new Mock<IProfileService>();
            var mockLogger = new Mock<ILogger>();

            var platformController = new PlatformController(
                mockLogger.Object,
                _mockUnitOfWork.Object,
                mockMembershipService.Object,
                mockProfile.Object);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref platformController);

            return platformController;
        }
    }
}
