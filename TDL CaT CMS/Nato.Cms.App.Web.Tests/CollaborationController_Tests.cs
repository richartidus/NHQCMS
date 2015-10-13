using System;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CollaborationController"/>.
    /// </summary>
    [TestClass]
    public class CollaborationController_Tests
    {
        /// <summary>
        /// Get a <see cref="CollaborationController"/> for use within a test.
        /// </summary>
        /// <returns>Returns a <see cref="CollaborationController"/> with Mocked objects.</returns>
        private CollaborationController GetMockedCollaborationsController()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            var collaborationController = new CollaborationController(
                MockObject.Get<ILogger>(),
                mockContext.Object,
                MockObject.Get<INotificationService>(),
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>()
                );

            return collaborationController;
        }

        /// <summary>
        /// Simple test.
        /// Collaboration Controller contains a method for ending any elapsed collaborations.
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_HasMethod_DoesNotThrowAnyExceptions()
        {
            var controller = GetMockedCollaborationsController();

            try
            {
                controller.EndElapsedCollaborations();
            }
            catch (Exception exception)
            {
                Assert.Fail(exception.Message);
            }
        }

        /// <summary>
        /// The EndElapsedCollaborations action should return a Json Result as a means to get feedback on the actions success.
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_ReturnsJson_TypeOfJsonResult()
        {
            var controller = GetMockedCollaborationsController();

            var result = controller.EndElapsedCollaborations();

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }
    }
}
