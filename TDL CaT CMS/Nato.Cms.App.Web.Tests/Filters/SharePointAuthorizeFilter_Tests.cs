using System.Net;
using System.Web;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Tests.Filters
{
    /// <summary>
    /// Tests for the SharePointAuthorizeAttribute filter class.
    /// </summary>
    [TestClass]
    public class SharePointAuthorizeFilter_Tests
    {
        /// <summary>
        /// Test to make sure UserHasSharePointCookie doesn't call SignOut when the user has a SharePoint cookie.
        /// </summary>
        [TestMethod]
        public void UserHasSharePointCookie_WithCookie_Test()
        {
            var mockContext = GetMockAuthorizationContext(true);

            var mockFormsAuthenticationService = new Mock<IFormsAuthenticationService>();
            mockFormsAuthenticationService.Setup(service => service.SignOut())
                .Callback(() => { Assert.Fail("SignOut was called!"); });

            var filter = new SharePointAuthorizeAttribute(new Mock<ILogger>().Object);
            filter.OnAuthorization(mockContext.Object, mockFormsAuthenticationService.Object);
        }

        /// <summary>
        /// Test to make sure UserHasSharePointCookie calls SignOut when the user does not have a SharePoint cookie.
        /// </summary>
        [TestMethod]
        public void UserHasSharePointCookie_WithoutCookie_Test()
        {
            var mockContext = GetMockAuthorizationContext(false);

            var signoutCalled = false;

            var mockFormsAuthenticationService = new Mock<IFormsAuthenticationService>();
            mockFormsAuthenticationService.Setup(service => service.SignOut()).Callback(() => { signoutCalled = true; });

            var filter = new SharePointAuthorizeAttribute(new Mock<ILogger>().Object);
            filter.OnAuthorization(mockContext.Object, mockFormsAuthenticationService.Object);

            Assert.IsTrue(signoutCalled);
        }

        /// <summary>
        /// Gets a mock AuthorizationContext with or without the SharePoint auth cookie session variable set.
        /// </summary>
        /// <param name="includeSpAuthCookie">Whether to include the SharePoint auth cookie session variable.</param>
        /// <returns>Mock AuthorizationContext.</returns>
        private Mock<AuthorizationContext> GetMockAuthorizationContext(bool includeSpAuthCookie)
        {
            var mockHttpContext = new Mock<HttpContextBase> { DefaultValue = DefaultValue.Mock };
            mockHttpContext.Setup(ctx => ctx.User.Identity.IsAuthenticated).Returns(true);

            if (includeSpAuthCookie)
            {
                var mockHttpSession = new MockHttpSession { [SharePointHelper.COOKIE_SESSION_VARIABLE] = new Cookie() };
                mockHttpContext.Setup(ctx => ctx.Session)
                    .Returns(mockHttpSession);
            }
            else
            {
                var mockHttpSession = new MockHttpSession { [SharePointHelper.COOKIE_SESSION_VARIABLE] = null };
                mockHttpContext.Setup(ctx => ctx.Session)
                    .Returns(mockHttpSession);
            }

            var mockContext = new Mock<AuthorizationContext> { DefaultValue = DefaultValue.Mock };
            mockContext.SetupGet(ctx => ctx.HttpContext).Returns(mockHttpContext.Object);

            return mockContext;
        }
    }
}
