using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Tests for the document service class
    /// </summary>
    [TestClass]
    public class DocumentsServiceTests : DocumentsServiceBase
    {
        /// <summary>
        /// Ensure that the collaboration object constructed by the service has set the collaboration to end at the end of the day
        /// </summary>
        [TestMethod]
        public void StartCollaboration_DocumentCollaborationTargetEndDateCorrect_TargetEndDateTimeSetToEndOfDay()
        {
            var systemUser = new SystemUser(
                It.IsAny<MembershipUser>(),
                It.IsAny<IUserProfile>(),
                It.IsAny<User>(),
                It.IsAny<UnitOfWork>(),
                It.IsAny<IMembershipService>());

            var collaboration = DocumentsService.StartCollaboration(
                EndDateForCollaboration,
                Revision,
                Collaborators,
                systemUser);

            Assert.AreEqual(EndDateForCollaboration, collaboration.TargetEndDate);
        }

        /// <summary>
        /// Ensure that collaboration setup on a document has been set up with provided revision
        /// </summary>
        [TestMethod]
        public void StartCollaboration_DocumentCollaborationDocumentSet_RevisionSetToProvidedDocument()
        {
            var systemUser = new SystemUser(
                It.IsAny<MembershipUser>(),
                It.IsAny<IUserProfile>(),
                It.IsAny<User>(),
                It.IsAny<UnitOfWork>(),
                It.IsAny<IMembershipService>());

            var collaboration = DocumentsService.StartCollaboration(
                EndDateForCollaboration,
                Revision,
                Collaborators,
                systemUser);

            Assert.AreEqual(Revision, collaboration.Revision);
        }

        /// <summary>
        /// Ensure state of revision has been updated to under collaboration
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureRevisionStateChanged_RevisionStateChangedToUnderCollaboration()
        {
            var systemUser = new SystemUser(
                It.IsAny<MembershipUser>(),
                It.IsAny<IUserProfile>(),
                It.IsAny<User>(),
                It.IsAny<UnitOfWork>(),
                It.IsAny<IMembershipService>());

            var collaboration = DocumentsService.StartCollaboration(
                EndDateForCollaboration,
                Revision,
                Collaborators,
                systemUser);

            Assert.AreEqual(RevisionStatus.UnderCollaboration, collaboration.Revision.Status);
        }

        /// <summary>
        /// Ensure the revision for the collaboration cannot be set to null.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureRevisionNotNull_ArgumentNullExceptionThrown()
        {
            try
            {
                DocumentsService.StartCollaboration(
                    EndDateForCollaboration,
                    null,
                    Collaborators,
                    It.IsAny<SystemUser>());
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("revision", ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Test to ensure that a repository call to save the document collaboration is made
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureCollaborationSaved_DocumentCollaborationRepositorySaveCalled()
        {
            var systemUser = new SystemUser(
                It.IsAny<MembershipUser>(),
                It.IsAny<IUserProfile>(),
                It.IsAny<User>(),
                It.IsAny<UnitOfWork>(),
                It.IsAny<IMembershipService>());

            bool saveMethodCalled = false;
            MockDocumentCollaborationRepository.Setup(repo => repo.Save(It.IsAny<DocumentCollaboration>()))
                .Callback(() => saveMethodCalled = true);

            DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators, systemUser);

            Assert.IsTrue(saveMethodCalled);
        }

        /// <summary>
        /// Test to ensure null collaborator list results in an exception being thrown
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureCollaboratorsNotNull_ArugmentNullExceptionThrown()
        {
            try
            {
                DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, null, It.IsAny<SystemUser>());
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("collaborators", ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Test to ensure empty list of collaborators throws an argument exception
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureCollaboratorsListNotEmpty_ArgumentExcpetionThrown()
        {
            var collaborators = new List<Collaborator>();

            try
            {
                DocumentsService.StartCollaboration(
                    EndDateForCollaboration,
                    Revision,
                    collaborators,
                    It.IsAny<SystemUser>());
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("collaborators", ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Ensure that collaborations can not be started where the end date is before todays date
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EndDateBeforeTodaysDate_ArgumentExceptionThrown()
        {
            var badDate = DateTime.UtcNow.Date.Subtract(new TimeSpan(1, 0, 0, 0));

            try
            {
                DocumentsService.StartCollaboration(badDate, Revision, Collaborators, It.IsAny<SystemUser>());
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("endDate", ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Ensure that when the collaboration is created the provided collaborators have also been added
        /// </summary>
        [TestMethod]
        public void StartCollaboration_CollaboratorsAddedToCollaboration_ReturnedCollaborationContainsCollaborators()
        {
            var systemUser = new SystemUser(
                It.IsAny<MembershipUser>(),
                It.IsAny<IUserProfile>(),
                It.IsAny<User>(),
                It.IsAny<UnitOfWork>(),
                It.IsAny<IMembershipService>());
            var collaboration = DocumentsService.StartCollaboration(
                EndDateForCollaboration,
                Revision,
                Collaborators,
                systemUser);

            foreach (var collaborator in Collaborators)
            {
                Assert.IsTrue(collaboration.Collaborators.Contains(collaborator));
            }
        }

        /// <summary>
        /// Ensure that if the supplied list of collaborators contains the same collaborator twice that it fails
        /// </summary>
        [TestMethod]
        public void StartCollaboration_NoDuplicateCollaboratorsAllowed_ArgumentExceptionThrown()
        {
            var badCollaboratorList = new List<Collaborator> { Collaborators.First(), Collaborators.First() };

            try
            {
                DocumentsService.StartCollaboration(
                    EndDateForCollaboration,
                    Revision,
                    badCollaboratorList,
                    It.IsAny<SystemUser>());
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("collaborators", ex.ParamName);
                return;
            }

            Assert.Fail();
        }

        /// <summary>
        /// Ensure notification is sent to the collaborator with correct text
        /// </summary>
        [TestMethod]
        public void StartCollaboration_NotificationSentToCollaborator_CorrectCallToSendNotificationMade()
        {
            var systemUser = new SystemUser(
                It.IsAny<MembershipUser>(),
                It.IsAny<IUserProfile>(),
                It.IsAny<User>(),
                It.IsAny<UnitOfWork>(),
                It.IsAny<IMembershipService>());

            var collaborator = Collaborators.First();
            bool sendNotificationCollaboratorCalled = false;

            var mainBody =
                string.Format(
                    @"You've been invited to collaborate on document: {0}. Collaboration on this document will end on the {1}. You have been allocated Read only access to the document.",
                    Revision.Document.DocumentNumber,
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

            DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators, systemUser);
            Assert.IsTrue(sendNotificationCollaboratorCalled);
        }

        /// <summary>
        /// Ensure that notifications are sent to each of the collaborators
        /// </summary>
        [TestMethod]
        public void StartCollaboration_NotificationsSentToEachCollaborators_SendNotificationCallCountMatchesCollaboratorCount()
        {
            int notificationCallCount = 0;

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
                .Callback(() => notificationCallCount++);

            var systemUser = new SystemUser(
                It.IsAny<MembershipUser>(),
                It.IsAny<IUserProfile>(),
                It.IsAny<User>(),
                It.IsAny<UnitOfWork>(),
                It.IsAny<IMembershipService>());
            DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators, systemUser);

            Assert.AreEqual(Collaborators.Count(), notificationCallCount);
        }

        /// <summary>
        /// Ensure that Revisions that are elapsed are set back to Draft
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaboration_SetRevisionStatus_SetToDraft()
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

            DocumentsService.EndElapsedCollaborations();

            Assert.AreEqual(RevisionStatus.Draft, expiredCollaborations.First().Revision.Status);
        }

        /// <summary>
        /// Ensure the save method is called for <see cref="DocumentCollaboration"/> when removing elapsed collaborations
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_SavesInDatabase_SaveIsCalled()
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

            DocumentsService.EndElapsedCollaborations();

            Assert.IsTrue(saveMethodCalled);
        }

        /// <summary>
        /// Ensure notification is sent to the collaborator with correct text
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_NotificationSentToCollaborators_CorrectCallToSendNotificationMade()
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

            DocumentsService.EndElapsedCollaborations();

            Assert.IsTrue(sendNotificationCollaboratorCalled);
        }

        /// <summary>
        /// Check that only one email is sent to each collaborator per document that is under collaboration
        /// document was put under collaboration)
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_NotificationSentToCollaborators_OnlySendsEmailOnce()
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

            DocumentsService.EndElapsedCollaborations();

            Assert.IsTrue(sendNotificationCollaboratorCalled == 1);
        }

        /// <summary>
        /// Test that setting the document collaboration returns the same mail builder
        /// </summary>
        [TestMethod]
        public void SetDocumentCollaboration_ReturnsCollaborationMailBuilder_IsCorrectType()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>());

            var actual = collaborationMailBuilder.SetDocumentCollaboration(GetExpiredCollaborations().FirstOrDefault());

            Assert.AreSame(collaborationMailBuilder, actual);
        }

        /// <summary>
        /// Test that when the document collaboration is set with no collaborators, an <see cref="ArgumentException"/> is thrown
        /// </summary>
        [TestMethod]
        public void SetDocumentCollaboration_SetWithEmptyCollaborators_ThrowsArgumentException()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>());
            var expiredCollaborations = GetExpiredCollaborations().FirstOrDefault();
            expiredCollaborations.Collaborators.Clear();

            try
            {
                collaborationMailBuilder.SetDocumentCollaboration(expiredCollaborations);
                Assert.Fail("No Argument Exception was thrown for an empty collaborators list");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed
            }
        }

        /// <summary>
        /// Test that when setting the reason for ending collaboration, that the type returned is the builder object
        /// </summary>
        [TestMethod]
        public void SetReason_ReturnsCollaborationMailBuilder_IsCorrectType()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>());

            var actual = collaborationMailBuilder.SetReason(CollaborationChangeReason.TimeExpired);

            Assert.AreSame(collaborationMailBuilder, actual);
        }

        /// <summary>
        /// Ensure that if the Set Message method is called, that the content of the message is validated
        /// to ensure that the message is not null or empty.
        /// </summary>
        [TestMethod]
        public void SetMessage_ChecksThatMessageIsNotNull_ThrowsArgumentException()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>());

            try
            {
                collaborationMailBuilder.SetMessage(null);
                Assert.Fail("ArgumentException not thrown");
            }
            catch (ArgumentException argumentException)
            {
                Assert.AreEqual("message", argumentException.ParamName);
            }
        }

        /// <summary>
        /// Ensure that when setting a message, that the object is returned.
        /// </summary>
        [TestMethod]
        public void SetMessage_GivenMessage_ReturnsCollaborationMailSender()
        {
            var collaborationMailBuilder = new CollaborationMailSender(It.IsAny<INotificationService>());

            var actual = collaborationMailBuilder.SetMessage("Test Message");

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
                    Revision.Document.DocumentNumber,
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

            var collaborationMailBuilder = new CollaborationMailSender(MockNotificationService.Object);

            var documentCollaboration = new DocumentCollaboration(EndDateForCollaboration, Revision);

            documentCollaboration.Collaborators.Add(new Collaborator(collaborator.User, CollaborationRight.Read));

            collaborationMailBuilder
                .SetDocumentCollaboration(documentCollaboration)
                .SetReason(CollaborationChangeReason.NewCollaboration)
                .SetMessage(message).Send();

            Assert.IsTrue(correctMessageBodyWasFormed);
        }
    }
}
