using System;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Unit tests for <see cref="MvcUrlService"/>.
    /// </summary>
    [TestClass]
    public class MvcUrlServiceTests
    {
        /// <summary>
        /// Ensure <see cref="MvcUrlService.GetAbsoluteUrl"/> returns a URL with spaces escaped.
        /// </summary>
        [TestMethod]
        public void GetAbsouluteUrl_SpacesAreEscaped_SpacesReplacedWithPercent20()
        {
            var urlHelperMock = new Mock<UrlHelper>();
            urlHelperMock.Setup(url => url.Action("Open", "Notification", It.IsAny<object>(), "https"))
                .Returns("https://customers.borwell.com/nato/CMS App Web/Notification/Open/64");

            var requestUri = new Uri("https://customers.borwell.com/nato/CMS App Web/");

            var mvcUrlService = new MvcUrlService(urlHelperMock.Object, requestUri);
            var absoluteUrl = mvcUrlService.GetAbsoluteUrl("Notification", "Open");

            Assert.IsFalse(absoluteUrl.Contains(" "));
        }
    }
}
