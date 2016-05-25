using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.Domain.Models.Tests.MockModels;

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
        /// <remarks>User identity value defaults to <see cref="UserModels.GetValidUser"/> Email property.</remarks>
        public static void MockControllerUserIdentity<TController>(ref TController controller)
            where TController : CmsController
        {
            var userMock = new Mock<IPrincipal>();
            userMock.Setup(principal => principal.Identity.Name).Returns(UserModels.GetValidUser().Email);

            var contextMock = new Mock<HttpContextBase>();
            contextMock.SetupGet(context => context.User)
                       .Returns(userMock.Object);

            var controllerContextMock = new Mock<ControllerContext>();
            controllerContextMock.SetupGet(controllerContext => controllerContext.HttpContext)
                                 .Returns(contextMock.Object);

            controller.ControllerContext = controllerContextMock.Object;
        }
    }
}
