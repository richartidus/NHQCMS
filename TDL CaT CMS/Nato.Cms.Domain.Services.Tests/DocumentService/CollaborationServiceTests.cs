using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.Tests.DocumentService
{
    /// <summary>
    /// Class responsible for testing the <see cref="DocumentCollaborationService"/> class.
    /// </summary>
    [TestClass]
    public class CollaborationServiceTests
    {
        /// <summary>
        /// Unit of work to use for testing purposes to simulate database interactions.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// Mocked Generic Repository for the <see cref="DocumentCollaboration"/>.
        /// </summary>
        private Mock<GenericRepository<DocumentCollaboration>> _documentCollaborationRepo;

        /// <summary>
        /// Mail sender for the collaboration service.
        /// </summary>
        private Mock<ICollaborationMailSender> _mailSender;

        /// <summary>
        /// Mock logger for the collaboration service.
        /// </summary>
        private Mock<ILogger> _logger;

        /// <summary>
        /// Mock <see cref="IAccountService"/> service for interacting with <see cref="Account"/> entities.
        /// </summary>
        private Mock<IAccountService> _accountService;

        /// <summary>
        /// Method run on each test initialisation. Create a new <see cref="UnitOfWork"/> object.
        /// </summary>
        [TestInitialize]
        public void InitializeTest()
        {
            _documentCollaborationRepo = UnitOfWorkMocker.MockCollaborationSetup();
            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork()
                .RegisterMockRepository(_documentCollaborationRepo.Object);

            _mailSender = new Mock<ICollaborationMailSender>(MockBehavior.Loose);
            _mailSender.SetupAllProperties();
            _mailSender.DefaultValue = DefaultValue.Mock;
            _accountService = new Mock<IAccountService>();
            _accountService.Setup(a => a.GetAll(false)).Returns(GenerateAccountsList());
            _logger = new Mock<ILogger>();
        }

        /// <summary>
        /// Ensure that providing null instead of a collaboration throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddMessageToCollaboration_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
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
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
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

            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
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
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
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
            const int userAId = 1;
            const int userBId = 2;

            // Setup the service.
            var userA = UserModels.GetValidUser(userAId);
            var userB = UserModels.GetValidUser(userBId);
            var collaboration = new Mock<DocumentCollaboration>();
            collaboration.Setup(c => c.OriginatorUser).Returns(userB);
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);

            // Conduct the 'IsOriginator' check.
            bool isOriginator = collaborationService.IsOriginator(collaboration.Object, userA);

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
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);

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
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);

            try
            {
                bool isOriginator = collaborationService.IsOriginator(null, user);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaboration", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="Collaborator"/> throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddCollaborators_GivenNullCollaborator_ThrowsArgumentNullException()
        {
            var user = UserModels.GetValidUser(1);
            IDocumentCollaborationService collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var mockCollaboration = new Mock<DocumentCollaboration>();

            try
            {
                collaborationService.AddCollaborators(null, mockCollaboration.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaborators", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that providing a null <see cref="DocumentCollaboration"/> throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AddCollaborators_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            var user = UserModels.GetValidUser(1);
            IDocumentCollaborationService collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);

            try
            {
                collaborationService.AddCollaborators(new List<Collaborator>(), null);
                Assert.Fail("${nameof(ArgumentNullException} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("collaboration", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="User"/> throws an
        /// <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void IsOriginator_GivenUser_ThrowsArgumentNullException()
        {
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var documentCollaboration = new Mock<DocumentCollaboration>();

            try
            {
                bool isOriginator = collaborationService.IsOriginator(documentCollaboration.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="DocumentCollaboration"/> that is not <see cref="DocumentCollaborationStatus.Open"/>
        /// throws a <see cref="ModelInvalidException"/>.
        /// </summary>
        [TestMethod]
        public void AddCallaborators_CollaborationNotOpen_ThrowsModelInvalidException()
        {
            var collaborationEndDate = DateTime.UtcNow.AddDays(-1);
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var documentCollaboration = DocumentCollaborationModels.GetCollaboration(collaborationEndDate);
            documentCollaboration.EndDate = DateTime.UtcNow;

            var collaborators = new List<Collaborator>()
            {
                new Collaborator(UserModels.GetValidUser(), CollaborationRight.Read)
            };

            Assert.IsTrue(documentCollaboration.Status != DocumentCollaborationStatus.Open);

            try
            {
                collaborationService.AddCollaborators(collaborators, documentCollaboration);
                Assert.Fail($"Name of {nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey("Status"));
            }
        }

        /// <summary>
        /// Ensures that providing <see cref="Collaborator"/> entities that are already within the <see cref="DocumentCollaboration"/>
        /// throws a <see cref="ModelInvalidException"/>.
        /// </summary>
        [TestMethod]
        public void AddCollaborators_NoNewCollaborators_ThrowsModelInvalidException()
        {
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var documentCollaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow);

            var collaborators = new List<Collaborator>()
            {
                new Collaborator(UserModels.GetValidUser(1), CollaborationRight.Read),
                new Collaborator(UserModels.GetValidUser(2), CollaborationRight.Read),
                new Collaborator(UserModels.GetValidUser(3), CollaborationRight.Read),
            };

            // Add them to the collaboration. This should thrown an error later in the test.
            documentCollaboration.Collaborators.AddRange(collaborators);

            try
            {
                collaborationService.AddCollaborators(collaborators, documentCollaboration);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.ContainsKey("collaborators"));
            }
        }

        /// <summary>
        /// Ensure that provided with valid parameters, the <see cref="DocumentCollaboration"/> is saved
        /// with new <see cref="Collaborator"/> attached.
        /// </summary>
        [TestMethod]
        public void AddCollaborators_GivenValidParameters_SavesCollaborationWithNewCollaborators()
        {
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var documentCollaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow);

            var collaborators = new List<Collaborator>()
            {
                new Collaborator(UserModels.GetValidUser(1), CollaborationRight.ReadWrite),
                new Collaborator(UserModels.GetValidUser(2), CollaborationRight.ReadWrite),
                new Collaborator(UserModels.GetValidUser(3), CollaborationRight.ReadWrite)
            };

            collaborationService.AddCollaborators(collaborators, documentCollaboration);

            _documentCollaborationRepo.Verify(repo => repo.Save(documentCollaboration));
        }

        /// <summary>
        /// Ensure that when <see cref="Collaborator"/>s have been added, the <see cref="ICollaborationMailSender"/>
        /// is used to notifiy the relevent <see cref="User"/>s.
        /// </summary>
        [TestMethod]
        public void AddCollaborators_GivenValidParameters_SendsNotification()
        {
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var documentCollaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow);

            var collaborators = new List<Collaborator>()
            {
                new Collaborator(UserModels.GetValidUser(1), CollaborationRight.ReadWrite),
                new Collaborator(UserModels.GetValidUser(2), CollaborationRight.ReadWrite),
                new Collaborator(UserModels.GetValidUser(3), CollaborationRight.ReadWrite)
            };

            collaborationService.AddCollaborators(collaborators, documentCollaboration);

            // Verify that the mail sender was setup correctly, and that the notification was sent.
            _mailSender.Verify(sender => sender.SetDocumentCollaboration(documentCollaboration));

            _mailSender.Verify(sender => sender
                .SetDocumentCollaboration(documentCollaboration)
                .SetReason(CollaborationChangeReason.NewCollaborators));

            _mailSender.Verify(sender => sender
                .SetDocumentCollaboration(documentCollaboration)
                .SetReason(CollaborationChangeReason.NewCollaborators)
                .SetNewCollaborators(collaborators));

            _mailSender.Verify(sender => sender
             .SetDocumentCollaboration(documentCollaboration)
                .SetReason(CollaborationChangeReason.NewCollaborators)
                .SetNewCollaborators(collaborators)
                .NotifyCollaborators(null));
        }

        /// <summary>
        /// Ensures that providing a null <see cref="DocumentCollaboration"/> to the
        /// <see cref="DocumentCollaborationService.AcknowledgeCollaboration(DocumentCollaboration, User)"/>
        /// method throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AcknowledgeCollaboration_GivenNullCollaboration_ThrowsArgumentNullException()
        {
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);

            try
            {
                collaborationService.AcknowledgeCollaboration(null, It.IsAny<User>());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaboration", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing a null <see cref="User"/> to the
        /// <see cref="DocumentCollaborationService.AcknowledgeCollaboration(DocumentCollaboration, User)"/>
        /// method throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AcknowledgeCollaboration_GivenNullUser_ThrowsArgumentNullException()
        {
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow.AddHours(5));

            try
            {
                collaborationService.AcknowledgeCollaboration(collaboration, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that if the provided <see cref="User"/> is not the originator of the provided
        /// <see cref="DocumentCollaboration"/>, ensure that a <see cref="ModelInvalidException"/>
        /// is thrown with the correct key.
        /// </summary>
        [TestMethod]
        public void AcknowledgeCollaboration_GivenUserNotOriginator_SetsModelError()
        {
            var user = UserModels.GetValidUser(2);
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow.AddHours(5));

            try
            {
                collaborationService.AcknowledgeCollaboration(collaboration, user);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException ex)
            {
                Assert.IsTrue(ex.ModelErrors.ContainsKey("user"));
            }
        }

        /// <summary>
        /// Ensures that if the provided <see cref="DocumentCollaboration"/> has its
        /// <see cref="DocumentCollaboration.AwaitingOriginatorAcknowledgement"/> property set to false,
        /// a <see cref="ModelInvalidException"/> is thrown with the correct key set.
        /// </summary>
        [TestMethod]
        public void AcknowledgeCollaboration_GivenCollaborationNotAwaitingOriginatorAcknowledgement_SetsModelError()
        {
            var user = UserModels.GetValidUser();
            var collaborationService = new DocumentCollaborationService(
                _unitOfWork.Object,
                _mailSender.Object,
                _logger.Object,
                _accountService.Object);
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.UtcNow.AddHours(5));

            try
            {
                collaborationService.AcknowledgeCollaboration(collaboration, user);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException ex)
            {
                Assert.IsTrue(ex.ModelErrors.ContainsKey("Status"));
            }
        }

        /// <summary>
        /// Generates a list of <see cref="Account"/> for testing purposes.
        /// </summary>
        /// <returns>A list of <see cref="Account"/>s.</returns>
        private IQueryable<Account> GenerateAccountsList()
        {
            var accounts = new List<Account>();
            var accountBuffer = new Account();
            for (int i = 0; i < 15; i++)
            {
                accountBuffer = new Account(i)
                    {
                        User = new User(i)
                        {
                            FirstName = "defaultFirstName",
                            LastName = "defaultLastName",
                            Email = "default@email.com"
                        },
                        Group = new Group("defaultGroup", i),
                        Role = AccountRole.HeadOfDelegation
                    };
                accounts.Add(accountBuffer);
            }

            return accounts.AsQueryable();
        }
    }
}
