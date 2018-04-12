using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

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
                collaborationService.AddMessageToCollaboration(null, "This is a message", It.IsAny<User>());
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
        public void AddMessageToCollaboration_GivenNullUser_ThrowsArgumentNullException()
        {
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            var collaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), UserModels.GetValidUser());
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
            var documentCollaborationRepo = new Mock<GenericRepository<DocumentCollaboration>>();
            _unitOfWork.RegisterMockRepository(documentCollaborationRepo.Object);
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            var collaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), UserModels.GetValidUser());

            collaborationService.AddMessageToCollaboration(collaboration, string.Empty, UserModels.GetValidUser());

            documentCollaborationRepo.Verify(repo => repo.Save(It.IsAny<DocumentCollaboration>()), Times.Never);
        }

        /// <summary>
        /// Ensure that providing a message saves the message with intended properties.
        /// </summary>
        [TestMethod]
        public void AddMessageToCollaboration_GivenMessage_SavesMessageWithIntendedProperties()
        {
            var collaborationMessageContent = "This is an example message that is be added to the collaboration.";
            var messageUser = UserModels.GetValidUser();
            var itemToBeSaved = default(CollaborationMessage);
            var collaborationMessageRepo = new Mock<GenericRepository<CollaborationMessage>>();
            collaborationMessageRepo.Setup(repo => repo.Save(It.IsAny<CollaborationMessage>()))
                .Callback<CollaborationMessage>((message) => itemToBeSaved = message);
            _unitOfWork.RegisterMockRepository(collaborationMessageRepo.Object);
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            var collaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), UserModels.GetValidUser());

            collaborationService.AddMessageToCollaboration(collaboration, collaborationMessageContent, messageUser);

            Assert.AreEqual(collaborationMessageContent, itemToBeSaved.Message);
            Assert.AreEqual(messageUser.Id, itemToBeSaved.Author.Id);
            Assert.AreEqual(collaboration, itemToBeSaved.Collaboration);
        }

        /// <summary>
        /// Ensures that providing a <see cref="User"/> that was not the originator to the <see cref="DocumentCollaboration"/>
        /// returns false.
        /// </summary>
        [TestMethod]
        public void IsOriginator_GivenNonOriginatorUser_ReturnsFalse()
        {
            // Setup the service.
            var user = UserModels.GetValidUser(1);
            var collaboration = new Mock<DocumentCollaboration>();
            collaboration.Setup(c => c.OriginatorUser).Returns(UserModels.GetValidUser(2));
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());

            // Conduct the 'IsOriginator' check.
            bool isOriginator = collaborationService.IsOriginator(collaboration.Object, user);

            // Check that the user is not the originator.
            Assert.IsFalse(isOriginator);
        }

        /// <summary>
        /// Ensures that providing a <see cref="User"/> that was the originator to the <see cref="DocumentCollaboration"/>
        /// returns true.
        /// </summary>
        [TestMethod]
        public void IsOriginator_GivenOriginatorUser_ReturnsTrue()
        {
            // Setup the service.
            var user = UserModels.GetValidUser(1);
            var collaboration = new Mock<DocumentCollaboration>();
            collaboration.Setup(c => c.OriginatorUser).Returns(user);
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());

            // Conduct the 'IsOriginator' check.
            bool isOriginator = collaborationService.IsOriginator(collaboration.Object, user);

            // Check that the user is not the originator.
            Assert.IsTrue(isOriginator);
        }

        /// <summary>
        /// Ensures that providing a null <see cref="DocumentCollaboration"/> throws an
        /// <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsOriginator_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            var user = UserModels.GetValidUser(1);
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());

            try
            {
                bool isOriginator = collaborationService.IsOriginator(null, user);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual(ex.ParamName, "collaboration");
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="Collaborator"/> throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddCollaborators_GivenNullCollaborator_ThrowsArgumentNullException()
        {
            var user = UserModels.GetValidUser(1);
            ICollaborationService collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            var mockCollaboration = new Mock<DocumentCollaboration>();

            try
            {
                collaborationService.AddCollaborators(null, mockCollaboration.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual(ex.ParamName, "collaborators");
            }
        }

        /// <summary>
        /// Ensure that providing a null <see cref="DocumentCollaboration"/> throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddCollaborators_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            var user = UserModels.GetValidUser(1);
            ICollaborationService collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());

            try
            {
                collaborationService.AddCollaborators(new List<Collaborator>(), null);
                Assert.Fail("${nameof(ArgumentNullException} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(exception.ParamName, "collaboration");
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="User"/> throws an
        /// <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsOriginator_GivenUser_ThrowsArgumentNullException()
        {
            var collaborationService = new CollaborationService(_unitOfWork.Object, _mailSender.Object, It.IsAny<ILogger>());
            var documentCollaboration = new Mock<DocumentCollaboration>();

            try
            {
                bool isOriginator = collaborationService.IsOriginator(documentCollaboration.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual(ex.ParamName, "user");
            }
        }
    }
}
