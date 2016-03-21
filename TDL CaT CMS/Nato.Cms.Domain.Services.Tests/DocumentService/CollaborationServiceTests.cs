using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UserService;
using System;

namespace Nato.Cms.Domain.Services.Tests.DocumentService
{
    /// <summary>
    /// Class responsible for testing the <see cref="CollaborationService"/> class.
    /// </summary>
    [TestClass]
    public class CollaborationServiceTests
    {
        /// <summary>
        /// Unit of work to use for testing purposes to simulate database interactions.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// Mail sender for the collaboration service.
        /// </summary>
        private CollaborationMailSender _mailSender;

        /// <summary>
        /// Method run on each test initialisation. Create a new <see cref="UnitOfWork"/> object.
        /// </summary>
        [TestInitialize]
        public void InitializeTest()
        {
            _unitOfWork = new Mock<UnitOfWork>();
            _mailSender = new CollaborationMailSender(It.IsAny<INotificationService>());
        }

        /// <summary>
        /// Ensure that providing null instead of a collaboration throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddMessageToCollaboration_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            try
            {
                var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender, It.IsAny<ILogger>());
                collaborationService.AddMessageToCollaboration(null, "This is a message", It.IsAny<SystemUser>());
                Assert.Fail("Argument Null Exception not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaboration", ex.ParamName);
            }
        }
    }
}
