using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.Tests.MockModels;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;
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
        private Mock<ICollaborationMailSender> _mailSender;

        /// <summary>
        /// Method run on each test initialisation. Create a new <see cref="UnitOfWork"/> object.
        /// </summary>
        [TestInitialize]
        public void InitializeTest()
        {
            _unitOfWork = new Mock<UnitOfWork>();

            _mailSender = new Mock<ICollaborationMailSender>();
        }

        /// <summary>
        /// Ensure that providing null instead of a collaboration throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddMessageToCollaboration_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            try
            {
                collaborationService.AddMessageToCollaboration(null, "This is a message", It.IsAny<SystemUser>());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaboration", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that providing null instead of a system user throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddMessageToCollaboration_GivenNullSystemUser_ThrowsArgumentNullException()
        {
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            var collaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision());
            try
            {
                collaborationService.AddMessageToCollaboration(collaboration, "This is a message", null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that providing an empty string as a message does not save the message.
        /// </summary>
        [TestMethod]
        public void AddMessageToCollaboration_GivenEmptyString_DoesNotSaveMessage()
        {
            var saveCalled = false;
            var documentCollaborationRepo = new Mock<GenericRepository<DocumentCollaboration>>();
            documentCollaborationRepo.Setup(repo => repo.Save(It.IsAny<DocumentCollaboration>()))
                .Callback<DocumentCollaboration>((documentCollaboration) => saveCalled = true);
            _unitOfWork.RegisterMockRepository(documentCollaborationRepo.Object);
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            var collaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision());

            collaborationService.AddMessageToCollaboration(collaboration, string.Empty, SystemUserModels.GetValidSystemUser());

            Assert.IsFalse(saveCalled);
        }

        [TestMethod]
        public void AddMessageToCollaboration_GivenEmptyString_SavesMessageWithIntendedProperties()
        {
            var collaborationMessageContent = "This is an example message that is be added to the collaboration.";
            var messageUser = SystemUserModels.GetValidSystemUser();
            var itemToBeSaved = default(CollaborationMessage);
            var collaborationMessageRepo = new Mock<GenericRepository<CollaborationMessage>>();
            collaborationMessageRepo.Setup(repo => repo.Save(It.IsAny<CollaborationMessage>()))
                .Callback<CollaborationMessage>((message) => itemToBeSaved = message);
            _unitOfWork.RegisterMockRepository(collaborationMessageRepo.Object);
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            var collaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision());

            collaborationService.AddMessageToCollaboration(collaboration, collaborationMessageContent, messageUser);

            Assert.AreEqual(collaborationMessageContent, itemToBeSaved.Message);
            Assert.AreEqual(messageUser.CmsUser.Id, itemToBeSaved.Author.Id);
            Assert.AreEqual(collaboration, itemToBeSaved.Collaboration);
        }

    }
}
