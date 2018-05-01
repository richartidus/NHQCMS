using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.Language.Flow;
using Nato.Cms.Common;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Models.Collaborations;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Tests for the document service class.
    /// </summary>
    [TestClass]
    public class DocumentsServiceTests : DocumentsServiceBase
    {
        /// <summary>
        /// Ensure that the collaboration object constructed by the service has set the collaboration to end at the end of the day.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_DocumentCollaborationTargetEndDateCorrect_TargetEndDateTimeSetToEndOfDay()
        {
            var user = new User();
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Revision = Revision,
                Collaborators = Collaborators,
                User = user
            };

            var collaboration = CollaborationService.StartCollaboration(collaborationDetails, user);

            Assert.AreEqual(EndDateForCollaboration.ToEndOfDay(), collaboration.TargetEndDate);
        }

        /// <summary>
        /// Ensure that collaboration setup on a document has been set up with provided revision.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_DocumentCollaborationDocumentSet_RevisionSetToProvidedDocument()
        {
            var user = new User();
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Revision = Revision,
                Collaborators = Collaborators,
                User = user
            };

            var collaboration = CollaborationService.StartCollaboration(collaborationDetails, user);

            Assert.AreEqual(Revision, collaboration.Revision);
        }

        /// <summary>
        /// Ensure state of revision has been updated to under collaboration.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureRevisionStateChanged_RevisionStateChangedToUnderCollaboration()
        {
            var user = new User();
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Revision = Revision,
                Collaborators = Collaborators,
                User = user
            };

            var collaboration = CollaborationService.StartCollaboration(collaborationDetails, user);

            Assert.AreEqual(RevisionStatus.UnderCollaboration, collaboration.Revision.Status);
        }

        /// <summary>
        /// Ensure the revision for the collaboration cannot be set to null.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureRevisionNotNull_ArgumentNullExceptionThrown()
        {
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Collaborators = Collaborators,
                User = UserModels.GetValidUser()
            };

            try
            {
                CollaborationService.StartCollaboration(collaborationDetails, null);
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual(nameof(NewCollaborationDetails.Revision), ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Test to ensure that a repository call to save the document collaboration is made.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureCollaborationSaved_DocumentCollaborationRepositorySaveCalled()
        {
            var user = new User();

            bool saveMethodCalled = false;
            MockDocumentCollaborationRepository.Setup(repo => repo.Save(It.IsAny<DocumentCollaboration>()))
                .Callback(() => saveMethodCalled = true);

            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Collaborators = Collaborators,
                Revision = Revision,
                User = user
            };

            CollaborationService.StartCollaboration(collaborationDetails, user);

            Assert.IsTrue(saveMethodCalled);
        }

        /// <summary>
        /// Test to ensure null collaborator list results in an exception being thrown.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureCollaboratorsNotNull_ArugmentNullExceptionThrown()
        {
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Collaborators = null,
                Revision = Revision,
                User = UserModels.GetValidUser()
            };

            try
            {
                CollaborationService.StartCollaboration(collaborationDetails, null);
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual(nameof(NewCollaborationDetails.Collaborators), ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Test to ensure empty list of collaborators throws an argument exception.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureCollaboratorsListNotEmpty_ArgumentExcpetionThrown()
        {
            var collaborators = new List<Collaborator>();
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Collaborators = collaborators,
                Revision = Revision,
                User = UserModels.GetValidUser()
            };

            try
            {
                CollaborationService.StartCollaboration(collaborationDetails, null);
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual(nameof(NewCollaborationDetails.Collaborators), ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Ensure that collaborations can not be started where the end date is before todays date.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EndDateBeforeTodaysDate_ArgumentExceptionThrown()
        {
            var badDate = DateTime.UtcNow.Date.Subtract(new TimeSpan(1, 0, 0, 0));
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = badDate,
                Collaborators = Collaborators,
                Revision = Revision,
                User = UserModels.GetValidUser()
            };

            try
            {
                CollaborationService.StartCollaboration(collaborationDetails, null);
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual(nameof(NewCollaborationDetails.EndDate), ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Ensure that when the collaboration is created the provided collaborators have also been added.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_CollaboratorsAddedToCollaboration_ReturnedCollaborationContainsCollaborators()
        {
            var user = new User();
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Collaborators = Collaborators,
                Revision = Revision,
                User = user
            };

            var collaboration = CollaborationService.StartCollaboration(collaborationDetails, user);

            foreach (var collaborator in Collaborators)
            {
                Assert.IsTrue(collaboration.Collaborators.Contains(collaborator));
            }
        }

        /// <summary>
        /// Ensure that if the supplied list of collaborators contains the same collaborator twice that it fails.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_NoDuplicateCollaboratorsAllowed_ArgumentExceptionThrown()
        {
            var badCollaboratorList = new List<Collaborator> { Collaborators.First(), Collaborators.First() };
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Collaborators = badCollaboratorList,
                Revision = Revision,
                User = UserModels.GetValidUser()
            };

            try
            {
                CollaborationService.StartCollaboration(collaborationDetails, null);
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual(nameof(NewCollaborationDetails.Collaborators), ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Ensure notification is sent to the collaborator with correct text.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_NotificationSentToCollaborator_CorrectCallToSendNotificationMade()
        {
            var user = new User();

            var collaborator = Collaborators.First();
            bool sendNotificationCollaboratorCalled = false;

            var mainBody =
                string.Format(
                    @"You've been invited to collaborate on document: {0}. Collaboration on this document will end on the {1}. You have been allocated Read only access to the document.",
                    Revision.Document.DocumentName,
                    EndDateForCollaboration.ToLongDateString());

            var stringBuilder = new StringBuilder();

            stringBuilder.AppendLine(mainBody);

            MockNotificationService.Setup(
                service =>
                    service.SendNotification(
                        collaborator.User,
                        Revision.Meeting.Group,
                        Notification.Categories.Action,
                        stringBuilder.ToString(),
                        "Documents",
                        "Document",
                        Revision.Document.Id))
                .Callback(() => sendNotificationCollaboratorCalled = true);

            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Collaborators = Collaborators,
                Revision = Revision,
                User = user
            };

            CollaborationService.StartCollaboration(collaborationDetails, user);
            Assert.IsTrue(sendNotificationCollaboratorCalled);
        }

        /// <summary>
        /// Ensure that notifications are sent to each of the collaborators.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_NotificationsSentToEachCollaborators_SendNotificationCallCountMatchesCollaboratorCount()
        {
            var usersNotified = new List<User>();

            Collaborators.Add(CreateCollaborator(2, "John", "Smith", CollaborationRight.ReadWrite));

            MockNotificationService.Setup(
                service =>
                    service.SendNotification(
                        It.IsAny<User>(),
                        It.IsAny<Group>(),
                        It.IsAny<Notification.Categories>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<int>()))
                .Callback<User, Group, Notification.Categories, string, string, string, int?>(
                (userNotified, b, c, d, f, g, t) => usersNotified.Add(userNotified));

            var user = new User();
            var collaborationDetails = new NewCollaborationDetails()
            {
                EndDate = EndDateForCollaboration,
                Collaborators = Collaborators,
                Revision = Revision,
                User = user
            };

            CollaborationService.StartCollaboration(collaborationDetails, null);

            // Ensure that the two collaborators and the originator user is notified.
            Assert.IsTrue(usersNotified.Count == 3);
            Assert.IsTrue(usersNotified.Contains(user)); // Ensure that the originator user was notified.

            foreach (var collaborator in Collaborators)
            {
                // Ensure collaborators were notified.
                Assert.IsTrue(usersNotified.Contains(collaborator.User));
            }
        }

        /// <summary>
        /// Ensure that Revisions that are elapsed are set back to Draft.
        /// </summary>
        [TestMethod]
        public void ExtendElapsedCollaboration_GivenElapsedCollaborations_ExtendsCollaborations()
        {
            // Revision is set to UnderCollaboration here.
            var expiredCollaborations = GetExpiredCollaborations();

            MockDocumentCollaborationRepository.Setup(
                repo =>
                    repo.Get(
                        It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<bool>()))
                .Returns(expiredCollaborations);

            // Capture all of the original target dates.
            Dictionary<int, DateTime> collaborationTargetDates = expiredCollaborations
                .ToDictionary(collaboration => collaboration.Id, collaboration => collaboration.TargetEndDate);

            CollaborationService.ExtendElapsedCollaborations();

            var allCollaborationsExtended = expiredCollaborations.All(collaboration => collaboration.TargetEndDate == collaborationTargetDates[collaboration.Id].AddDays(1));

            Assert.IsTrue(allCollaborationsExtended);
        }

        /// <summary>
        /// Ensure the save method is called for <see cref="DocumentCollaboration"/> when removing elapsed collaborations.
        /// </summary>
        [TestMethod]
        public void ExtendElapsedCollaborations_SavesInDatabase_SaveIsCalled()
        {
            var saveMethodCalled = false;

            var expiredCollaborations = GetExpiredCollaborations();

            MockDocumentCollaborationRepository.Setup(
                repo =>
                    repo.Get(
                        It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<bool>()))
                .Returns(expiredCollaborations);

            MockDocumentCollaborationRepository.Setup(repo => repo.Save(It.IsAny<DocumentCollaboration>()))
                .Callback(() => saveMethodCalled = true);

            CollaborationService.ExtendElapsedCollaborations();

            Assert.IsTrue(saveMethodCalled);
        }

        /// <summary>
        /// Ensure notification is sent to the collaborator with correct text.
        /// </summary>
        [TestMethod]
        public void ExtendElapsedCollaborations_NotificationSentToCollaborators_CorrectCallToSendNotificationMade()
        {
            var sendNotificationCollaboratorCalled = false;
            var expiredCollaborations = GetExpiredCollaborations();

            MockDocumentCollaborationRepository.Setup(
                repo =>
                    repo.Get(
                        It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<bool>()))
                .Returns(expiredCollaborations);

            MockNotificationService.Setup(
                service =>
                    service.SendNotification(
                        It.IsAny<User>(),
                        It.IsAny<Group>(),
                        It.IsAny<Notification.Categories>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<int>()))
                .Callback(() => sendNotificationCollaboratorCalled = true);

            CollaborationService.ExtendElapsedCollaborations();

            Assert.IsTrue(sendNotificationCollaboratorCalled);
        }

        /// <summary>
        /// Check that only one email is sent to each collaborator per document that is under collaboration.
        /// </summary>
        [TestMethod]
        public void ExtendElapsedCollaborations_NotificationSentToCollaborators_OnlySendsEmailsToContributors()
        {
            var sendNotificationCollaboratorCalled = 0;
            var expiredCollaborations = GetExpiredCollaborations();

            MockDocumentCollaborationRepository.Setup(
                repo =>
                    repo.Get(
                        It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<bool>()))
                .Returns(expiredCollaborations);

            MockNotificationService.Setup(
                service =>
                    service.SendNotification(
                        It.IsAny<User>(),
                        It.IsAny<Group>(),
                        It.IsAny<Notification.Categories>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<int>()))
                .Callback(() => sendNotificationCollaboratorCalled++);

            CollaborationService.ExtendElapsedCollaborations();

            // Email is sent only to the originator (1) for each collaboration (3).
            Assert.IsTrue(sendNotificationCollaboratorCalled == 3);
        }

        /// <summary>
        /// Test that setting the document collaboration returns the same mail builder.
        /// </summary>
        [TestMethod]
        public void SetDocumentCollaboration_ReturnsCollaborationMailBuilder_IsCorrectType()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>(), It.IsAny<IUrlService>());

            var actual = collaborationMailBuilder.SetDocumentCollaboration(GetExpiredCollaborations().FirstOrDefault());

            Assert.AreSame(collaborationMailBuilder, actual);
        }

        /// <summary>
        /// Test that when the document collaboration is set with no collaborators, an <see cref="ArgumentException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void SetDocumentCollaboration_SetWithEmptyCollaborators_ThrowsArgumentException()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>(), It.IsAny<IUrlService>());
            var expiredCollaborations = GetExpiredCollaborations().FirstOrDefault();
            expiredCollaborations.Collaborators.Clear();

            try
            {
                collaborationMailBuilder.SetDocumentCollaboration(expiredCollaborations).NotifyCollaborators(null);
                Assert.Fail("No Argument Exception was thrown for an empty collaborators list");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Test that when setting the reason for ending collaboration, that the type returned is the builder object.
        /// </summary>
        [TestMethod]
        public void SetReason_ReturnsCollaborationMailBuilder_IsCorrectType()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>(), It.IsAny<IUrlService>());

            var actual = collaborationMailBuilder.SetReason(CollaborationChangeReason.NewCollaboration);

            Assert.AreSame(collaborationMailBuilder, actual);
        }

        /// <summary>
        /// Ensure that when setting a message, that the object is returned.
        /// </summary>
        [TestMethod]
        public void SetMessage_GivenMessage_ReturnsCollaborationMailSender()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>(), It.IsAny<IUrlService>());

            var actual = collaborationMailBuilder.SetCustomMessage("Test Message");

            Assert.IsInstanceOfType(actual, typeof(CollaborationMailSender));
        }

        /// <summary>
        /// Ensure that the message is appended to the body of the email.
        /// </summary>
        [TestMethod]
        public void SetMessage_WhenGivenMessage_MessageIsAppendedToBody()
        {
            var stringBuilder = new StringBuilder();

            var message = "Test Message";

            var mainBody =
                string.Format(
                    @"You've been invited to collaborate on document: {0}. Collaboration on this document will end on the {1}. You have been allocated Read only access to the document.",
                    Revision.Document.DocumentName,
                    EndDateForCollaboration.ToLongDateString());

            stringBuilder.AppendLine(mainBody);
            stringBuilder.AppendLine(message);

            var collaborator = Collaborators.First();
            bool correctMessageBodyWasFormed = false;

            MockNotificationService.Setup(
                service =>
                    service.SendNotification(
                        collaborator.User,
                        Revision.Meeting.Group,
                        Notification.Categories.Action,
                        stringBuilder.ToString(),
                        "Documents",
                        "Document",
                        Revision.Document.Id))
                .Callback(() => correctMessageBodyWasFormed = true);

            var collaborationMailBuilder = new CollaborationMailSender(MockNotificationService.Object, It.IsAny<IUrlService>());

            var documentCollaboration = new DocumentCollaboration(EndDateForCollaboration, Revision, UserModels.GetValidUser());

            documentCollaboration.Collaborators.Add(new Collaborator(collaborator.User, CollaborationRight.Read));

            collaborationMailBuilder
                .SetDocumentCollaboration(documentCollaboration)
                .SetReason(CollaborationChangeReason.NewCollaboration)
                .SetCustomMessage(message).NotifyCollaborators(null);

            Assert.IsTrue(correctMessageBodyWasFormed);
        }

        /// <summary>
        /// Ensure that all collaborators are sent an email when a new message is added to the collaboration.
        /// </summary>
        [TestMethod]
        public void NotifyCollaboratorsOfNewMessage_GivenMessage_SendsMessageToAllCollaborators()
        {
            var collaborationsSentTo = new List<User>();
            var notificationService = new Mock<INotificationService>();

            SetupSendNotificationService(notificationService)
            .Callback<User, Group, Notification.Categories, string, string, string, int?>(
                (user, group, category, message, controller, action, actionId) => collaborationsSentTo.Add(user));

            var revision = RevisionModels.GetValidRevisionWithDocument(DocumentModels.GetValidAc322DocumentModel(1));
            var collaborationMailSender = new CollaborationMailSender(notificationService.Object, It.IsAny<IUrlService>());
            var collaborationMessage = new CollaborationMessage()
            {
                Collaboration = new DocumentCollaboration(DateTime.UtcNow, revision.Object, UserModels.GetValidUser()),
                Message = "This is an example message.",
                TimeSubmitted = DateTime.UtcNow,
                Author = UserModels.GetValidUser()
            };
            var collaborators = new List<Collaborator>()
            {
                new Collaborator(new User(2), CollaborationRight.Read),
                new Collaborator(new User(3), CollaborationRight.Read)
            };
            collaborationMessage.Collaboration.Collaborators.AddRange(collaborators);

            collaborationMailSender.NotifyNewMessage(collaborationMessage, UserModels.GetValidUser());
            var emailSentToAllCollaborators = collaborators.All(collaborator => collaborationsSentTo.Any(user => user.Id == collaborator.User.Id));
            Assert.IsTrue(emailSentToAllCollaborators);
        }

        /// <summary>
        /// Setup the <see cref="NotificationService.SendNotification(User, Group, Notification.Categories, string, string, string, int?)"/>
        /// method for mocking.
        /// </summary>
        /// <param name="mock">Existing notification service mock to setup further.</param>
        /// <returns>Notification service that has been associated setup configuration.</returns>
        private ISetup<INotificationService> SetupSendNotificationService(Mock<INotificationService> mock)
        {
            return mock.Setup(service => service.SendNotification(
                It.IsAny<User>(),
                It.IsAny<Group>(),
                It.IsAny<Notification.Categories>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>()));
        }
    }
}
