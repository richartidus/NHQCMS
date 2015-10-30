using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Controllers;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit Tests for <see cref="LogoController"/>
    /// </summary>
    [TestClass]
    public class LogoController_Tests
    {
        /// <summary>
        /// Use for converting JSON to string
        /// </summary>
        private JavaScriptSerializer serializer = new JavaScriptSerializer();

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
        /// <param name="stream"></param>
        /// <returns></returns>
        private static Mock<HttpPostedFileBase> MockPostedFile(MemoryStream stream, string imageType, string fileName)
        {
            var mockPostedFile = new Mock<HttpPostedFileBase>();
            mockPostedFile.Setup(file => file.ContentType).Returns(imageType);
            mockPostedFile.Setup(file => file.InputStream).Returns(stream);
            mockPostedFile.Setup(file => file.FileName).Returns(fileName);

            return mockPostedFile;
        }

        /// <summary>
        /// Returns a Logo Controller for use in testing
        /// </summary>
        /// <returns></returns>
        private LogoController GetController()
        {
            var unitOfWorkMock = UnitOfWorkMocker.MockUnitOfWork();

            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockDataLinkSetup().Object);

            var mockTransaction = new Mock<ITransaction>();
            var mockGroup = new Mock<GenericRepository<Group>>();
            mockGroup.Setup(g => g.Get(It.IsAny<int>())).Returns(new Group("Test Group"));
            mockGroup.Setup(mg => mg.BeginTransaction()).Returns(mockTransaction.Object);
            unitOfWorkMock.RegisterMockRepository(mockGroup.Object);

            var controller = new LogoController(MockObject.Get<ILogger>(), unitOfWorkMock.Object, MockPermissionObjectsHelper.GetMockMembershipService().Object, MockObject.Get<IProfileService>(), "http://www.example.com/");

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
            JsonResult controllerResult = GetController().Save(viewModel);

            var actual = serializer.Serialize(controllerResult.Data);

            Assert.AreEqual("{\"Success\":false}", actual);
        }

        /// <summary>
        /// Ensure that a valid post returns success = true
        /// </summary>
        [TestMethod]
        public void Save_SavesSuccessfully_ReturnsSuccess()
        {
            var stream = GetImageMemoryStream(800, ImageFormat.Png);
            var mockPostedFile = MockPostedFile(stream, "image/png", new string('*', 99));
            var viewModel = new LogoViewModel { Image = mockPostedFile.Object };
            JsonResult controllerResult = GetController().Save(viewModel);

            var actual = serializer.Serialize(controllerResult.Data);

            Assert.AreEqual("{\"Success\":true}", actual);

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
            JsonResult controllerResult = GetController().Save(viewModel);

            var actual = serializer.Serialize(controllerResult.Data);

            Assert.AreEqual("{\"Success\":false}", actual);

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
                JsonResult controllerResult = GetController().Save(viewModel);
                var actual = serializer.Serialize(controllerResult.Data);
                Assert.AreEqual("{\"Success\":true}", actual);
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
            var controllerResult = GetController().Save(viewModel);

            var actual = serializer.Serialize(controllerResult.Data);

            Assert.AreEqual("{\"Success\":false}", actual);

            stream.Dispose();
        }
        /// <summary>
        /// Ensure that the file name is set to something random
        /// </summary>
        [TestMethod]
        public void SetViewModel_ImageNameIsChanged_ChangedToSomethingRandom()
        {
            var logoHelper = new LogoHelper();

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
