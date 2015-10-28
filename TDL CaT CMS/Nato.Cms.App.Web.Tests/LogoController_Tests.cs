using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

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
        /// Returns a Logo Controller for use in testing
        /// </summary>
        /// <returns></returns>
        private LogoController GetController()
        {
            var unitOfWorkMock = MockPermissionObjectsHelper.GetMockUnitOfWork();
            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            unitOfWorkMock.RegisterMockRepository(UnitOfWorkMocker.MockDataLinkSetup().Object);
            var controller = new LogoController(MockObject.Get<ILogger>(), unitOfWorkMock.Object, MockPermissionObjectsHelper.GetMockMembershipService().Object, MockObject.Get<IProfileService>());
            return controller;
        }

        /// <summary>
        /// Ensure that an empty image file is rejected resulting in an error being returned
        /// </summary>
        [TestMethod]
        public void Save_ChecksForEmptyImage_ReturnsError()
        {
            var mockPostedFile = new Mock<HttpPostedFileBase>();

            JsonResult controllerResult = GetController().Save(mockPostedFile.Object);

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

            var mockPostedFile = new Mock<HttpPostedFileBase>();
            mockPostedFile.Setup(file => file.ContentType).Returns("image/png");
            mockPostedFile.Setup(file => file.InputStream).Returns(stream);

            JsonResult controllerResult = GetController().Save(mockPostedFile.Object);

            var actual = serializer.Serialize(controllerResult.Data);

            Assert.AreEqual("{\"Success\":true}", actual);
        }

        /// <summary>
        /// When an invalid image type is uploaded, return error
        /// </summary>
        [TestMethod]
        public void Save_InvalidImageType_ReturnsError()
        {
            var stream = GetImageMemoryStream(800, ImageFormat.Tiff);

            var mockPostedFile = new Mock<HttpPostedFileBase>();
            mockPostedFile.Setup(file => file.ContentType).Returns("image/x-tiff");
            mockPostedFile.Setup(file => file.InputStream).Returns(stream);

            JsonResult controllerResult = GetController().Save(mockPostedFile.Object);

            var actual = serializer.Serialize(controllerResult.Data);

            Assert.AreEqual("{\"Success\":false}", actual);
        }
    }
}
