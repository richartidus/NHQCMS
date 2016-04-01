using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.GroupsLogo;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit Tests for <see cref="LogoController"/>
    /// </summary>
    [TestClass]
    public class LogoController_Tests
    {
        /// <summary>
        /// Get an image as a byte array
        /// </summary>
        /// <param name="size">width and height of the image</param>
        /// <returns>Returns an image</returns>
        private MemoryStream GetImageMemoryStream(int size, ImageFormat format)
        {
            var image = new Bitmap(size, size);
            var memoryStream = new MemoryStream();
            image.Save(memoryStream, format);

            return memoryStream;
        }

        /// <summary>
        /// Returns a mock of the posted image
        /// </summary>
        private static Mock<HttpPostedFileBase> MockPostedFile(MemoryStream stream, string imageType, string fileName)
        {
            var mockPostedFile = new Mock<HttpPostedFileBase>();
            mockPostedFile.Setup(file => file.ContentType).Returns(imageType);
            mockPostedFile.Setup(file => file.InputStream).Returns(stream);
            mockPostedFile.Setup(file => file.FileName).Returns(fileName);

            return mockPostedFile;
        }

        /// <summary>
        /// Get a mock <see cref="Group"/> under the normal circumstances
        /// </summary>
        /// <returns>Returns a mocked group where the user is apart of group (id = 0 by default)</returns>
        private Mock<GenericRepository<Account>> GetMockedAccount()
        {
            return MockAccount(new CapabilityTeam("Test Group", 1));
        }

        /// <summary>
        /// Get a mock <see cref="Group"/> where the user is not part of the group being changed
        /// </summary>
        /// <returns>Returns a mocked group where the user is apart of group (id = 8)</returns>
        private Mock<GenericRepository<Account>> GetMockedAccountWrongGroup()
        {
            return MockAccount(GroupModels.GetInvalidGroup());
        }

        /// <summary>
        /// Returns a MockAccount object for use with building a controller
        /// </summary>
        /// <param name="group">Group of the account</param>
        /// <returns>Mocked Account object</returns>
        private static Mock<GenericRepository<Account>> MockAccount(CapabilityTeam group)
        {
            var mockAccount = new Mock<GenericRepository<Account>>();
            mockAccount.Setup(setup => setup.Get(false))
                .Returns(
                    new List<Account>
                    {
                        new Account
                        {
                            User = new User(1),
                            Group = group,
                            Status = Account.AccountStatus.Activated
                        }
                    });

            return mockAccount;
        }

        /// <summary>
        /// Sets up a mock <see cref="UnitOfWork"/> object for use within tests.
        /// </summary>
        /// <param name="mockAccount">The mock <see cref="Account"/> object to populate unit of work with.</param>
        /// <returns>Mock <see cref="UnitOfWork"/> object containing the <see cref="Account"/> provided.</returns>
        private Mock<UnitOfWork> SetupUnitOfWork(IMock<GenericRepository<Account>> mockAccount = null)
        {
            var unitOfWorkMock = UnitOfWorkMocker.MockUnitOfWork();

            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object)
                .RegisterMockRepository(UnitOfWorkMocker.MockDataLinkSetup().Object)
                .RegisterMockRepository(UnitOfWorkMocker.MockUserSetup().Object);

            var mockTransaction = new Mock<ITransaction>();
            var mockGroup = new Mock<GenericRepository<Group>>();
            mockGroup.Setup(g => g.Get(It.IsAny<int>())).Returns(GroupModels.GetValidGroup);
            mockGroup.Setup(mg => mg.BeginTransaction()).Returns(mockTransaction.Object);
            unitOfWorkMock.RegisterMockRepository(mockGroup.Object);

            unitOfWorkMock.RegisterMockRepository(mockAccount.Object);

            return unitOfWorkMock;
        }

        /// <summary>
        /// Returns a Logo Controller for use in testing.
        /// </summary>
        /// <param name="unitOfWorkMock">Mock <see cref="UnitOfWork"/> for constructing the controller.</param>
        /// <returns>Logo Controller, constructed from the <see cref="UnitOfWork"/> provided.</returns>
        private LogoController GetController(Mock<UnitOfWork> unitOfWorkMock)
        {
            var controller = new LogoController(
                MockObject.Get<ILogger>(),
                unitOfWorkMock.Object,
                MockPermissionObjectsHelper.GetMockMembershipService().Object,
                MockObject.Get<IProfileService>(),
                "http://www.example.com/");

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            return controller;
        }

        /// <summary>
        /// Ensure that an empty image file is rejected resulting in an error being returned
        /// </summary>
        [TestMethod]
        public void Save_ChecksForEmptyImage_ReturnsError()
        {
            var mockPostedFile = new Mock<HttpPostedFileBase>();
            var viewModel = new LogoViewModel { Image = mockPostedFile.Object };
            var mockUnitOfWork = SetupUnitOfWork(GetMockedAccount());

            var controllerResult = GetController(mockUnitOfWork).Save(viewModel) as ViewResult;

            Assert.AreEqual("~\\Views\\Shared\\ErrorAlert.cshtml", controllerResult.ViewName);
        }

        /// <summary>
        /// Should not be able to upload an image to a group you are not a part of
        /// </summary>
        [TestMethod]
        public void Save_TryToUploadImageToWrongGroup_ReturnsCorrectError()
        {
            var stream = GetImageMemoryStream(800, ImageFormat.Png);
            var mockPostedFile = MockPostedFile(stream, "image/png", new string('*', 99));
            var viewModel = new LogoViewModel { Image = mockPostedFile.Object };
            var mockUnitOfWork = SetupUnitOfWork(GetMockedAccount());
            mockUnitOfWork.Setup(repository => repository.GetRepository<Group>()
                .Get(It.IsAny<int>())).Returns(GroupModels.GetInvalidGroup);
            var controllerResult = GetController(mockUnitOfWork).Save(viewModel) as ViewResult;

            Assert.AreEqual("Logo Upload Failed", controllerResult.ViewData["ErrorMessage"]);

            stream.Dispose();
        }

        /// <summary>
        /// When an invalid image type is uploaded, return error
        /// </summary>
        [TestMethod]
        public void Save_InvalidImageType_ReturnsError()
        {
            var stream = GetImageMemoryStream(800, ImageFormat.Png);
            var mockPostedFile = MockPostedFile(stream, "invalid file type", new string('*', 99));
            var viewModel = new LogoViewModel { Image = mockPostedFile.Object };
            var mockUnitOfWork = SetupUnitOfWork(GetMockedAccount());
            var controllerResult = GetController(mockUnitOfWork).Save(viewModel) as ViewResult;

            Assert.AreEqual("~\\Views\\Shared\\ErrorAlert.cshtml", controllerResult.ViewName);

            stream.Dispose();
        }

        /// <summary>
        /// For each image type, assert that the image type is allowed
        /// </summary>
        [TestMethod]
        public void Save_ValidImageTypes_ReturnSuccess()
        {
            var stream = GetImageMemoryStream(800, ImageFormat.Png);

            var listOfAcceptableFileTypes = new List<string>
            {
                "image/gif",
                "image/jpeg",
                "image/pjpeg",
                "image/png"
            };

            foreach (var fileType in listOfAcceptableFileTypes)
            {
                var mockPostedFile = MockPostedFile(stream, fileType, new string('*', 99));
                var viewModel = new LogoViewModel { Image = mockPostedFile.Object };
                var mockUnitOfWork = SetupUnitOfWork(GetMockedAccount());
                var controllerResult = GetController(mockUnitOfWork).Save(viewModel) as RedirectToRouteResult;

                Assert.AreEqual(
                    "Edit",
                    controllerResult.RouteValues.Values.FirstOrDefault(value => ReferenceEquals(value, "Edit")));
                Assert.AreEqual(
                    "Group",
                    controllerResult.RouteValues.Values.FirstOrDefault(value => ReferenceEquals(value, "Group")));
            }

            stream.Dispose();
        }

        /// <summary>
        /// Do not allow file names that are longer than 100 characters long
        /// </summary>
        [TestMethod]
        public void Save_InvalidFileSize_ReturnsError()
        {
            var stream = GetImageMemoryStream(800, ImageFormat.Png);
            var mockPostedFile = MockPostedFile(stream, "image/png", new string('*', 100));
            var viewModel = new LogoViewModel { Image = mockPostedFile.Object };
            var mockUnitOfWork = SetupUnitOfWork(GetMockedAccount());
            var controllerResult = GetController(mockUnitOfWork).Save(viewModel) as ViewResult;

            Assert.AreEqual("~\\Views\\Shared\\ErrorAlert.cshtml", controllerResult.ViewName);

            stream.Dispose();
        }

        /// <summary>
        /// Ensure that the file name is set to something random
        /// </summary>
        [TestMethod]
        public void SetViewModel_ImageNameIsChanged_ChangedToSomethingRandom()
        {
            var logoHelper = new Logo();

            var stream = GetImageMemoryStream(800, ImageFormat.Png);
            var mockPostedFile = MockPostedFile(stream, "image/png", new string('*', 100));
            var viewModel = new LogoViewModel { Image = mockPostedFile.Object };

            var result = logoHelper.SetViewModel(viewModel).ToString();

            Guid guid;
            Guid.TryParse(result, out guid);

            if (guid == null)
            {
                Assert.Fail("Was not a guid");
            }
        }
    }
}
