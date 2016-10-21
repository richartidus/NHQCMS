using System;
using Microsoft.SharePoint.Client;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.Domain.Services.Tests.SharePointServices
{
    /// <summary>
    /// Tests for the <see cref="SharePointCalendarServiceTests"/>.
    /// </summary>
    [TestClass]
    public class SharePointCalendarServiceTests
    {
        /// <summary>
        /// Web service for use in tests.
        /// </summary>
        private Mock<ISharePointWebService> _webService;

        /// <summary>
        /// Setups the testing enviorment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _webService = new Mock<ISharePointWebService>();
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is passed into the constructor.
        /// </summary>
        [TestMethod]
        public void SharePointCalendarService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var sharePointCalendarService = new SharePointCalendarService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("sharePointWebService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that creating the calendar retrieves the root <see cref="Web"/>.
        /// </summary>
        [TestMethod]
        public void CreateCalendar_GivenRequest_GetsRootWeb()
        {
            var sharePointCalendarService = new SharePointCalendarService(_webService.Object);

            sharePointCalendarService.CreateCalendar();

            _webService.Verify(service => service.GetRootWeb(), Times.Once);
        }

        /// <summary>
        /// Ensures that creating the calendar creates the <see cref="List"/>.
        /// </summary>
        [TestMethod]

        public void CreateCalendar_GivenRequest_CreatesList()
        {
            var sharePointCalendarService = new SharePointCalendarService(_webService.Object);

            sharePointCalendarService.CreateCalendar();

            _webService.Verify(service => service.CreateList(It.IsAny<Web>(), It.IsAny<ListCreationInformation>()), Times.Once);
        }
    }
}
