using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using Moq;
using Nato.Cms.App.Web.Controllers;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    /// <summary>
    /// Mocker for mocking the <see cref="HttpContextBase.User"/> within a controller.
    /// </summary>
    public static class ControllerUserIdentityMocker
    {
        /// <summary>
        /// Returns a mock controller of the type provided, with the User Identity context mocked.
        /// </summary>
        /// <typeparam name="TController">Generic controller of type <see cref="CmsController"/>.</typeparam>
        /// <param name="controller">Controller to mock User Identity context for.</param>
        /// <param name="userIdentity">The User Identity Name value to return within the mock.</param>
        /// <returns>Mocked controller of type provided, with the User Identity context mocked.</returns>
        public static TController MockControllerUserIdentity<TController>(TController controller, string userIdentity)
            where TController : CmsController
        {
            var userMock = new Mock<IPrincipal>();
            userMock.Setup(principal => principal.Identity.Name).Returns(userIdentity);

            var contextMock = new Mock<HttpContextBase>();
            contextMock.SetupGet(context => context.User)
                       .Returns(userMock.Object);

            var controllerContextMock = new Mock<ControllerContext>();
            controllerContextMock.SetupGet(controllerContext => controllerContext.HttpContext)
                                 .Returns(contextMock.Object);

            controller.ControllerContext = controllerContextMock.Object;

            return controller;
        }
    }
}
