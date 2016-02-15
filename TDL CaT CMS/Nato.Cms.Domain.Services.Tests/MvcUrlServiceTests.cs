using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Test class for <see cref="MvcUrlService"/>class
    /// </summary>
    [TestClass]
    public class MvcUrlServiceTests
    {
        /// <summary>
        /// Ensures that if a url has spaces in it they are escaped
        /// </summary>
        [TestMethod]
        public void GetAbsouluteUrl_SpacesAreEscaped_SpacesReplacedWithPercent20()
        {
            var urlHelperMock = new Mock<UrlHelper>();
            urlHelperMock.Setup(url => url.Action("Open", "Notification", It.IsAny<object>(), "https"))
                .Returns("https://customers.borwell.com/nato/CMS App Web/Notification/Open/64");

            var mvcUrlService = new MvcUrlService(urlHelperMock.Object);
            var absoluteUrl = mvcUrlService.GetAbsoluteUrl("Notification", "Open");

            Assert.IsFalse(absoluteUrl.Contains(" "));

        }
    }
}
