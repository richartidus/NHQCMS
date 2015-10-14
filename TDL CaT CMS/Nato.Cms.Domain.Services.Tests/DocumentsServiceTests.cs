using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Nato.Cms.Common.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Tests for the document service class
    /// </summary>
    [TestClass]
    public class DocumentsServiceTests
    {

        /// <summary>
        /// Common end date for use in tests
        /// </summary>
        private DateTime EndDateForCollaboration { get; set; }

        /// <summary>
        /// Common revision for use in tests
        /// </summary>
        private Revision Revision { get; set; }

        /// <summary>
        /// Common documents service for use in tests
        /// </summary>
        private DocumentsService DocumentsService { get; set; }

        /// <summary>
        /// Mock notification service for use in tests
        /// </summary>
        private Mock<INotificationService> MockNotificationService { get; set; }

        /// <summary>
        /// Collaborators to use in test
        /// </summary>
        private ICollection<Collaborator> Collaborators { get; set; }

        /// <summary>
        /// Document collaboration mock used by the document service.
        /// </summary>
        private Mock<GenericRepository<DocumentCollaboration>> MockDocumentCollaborationRepository { get; set; }

        /// <summary>
        /// Initialise tests
        /// </summary>
        [TestInitialize]
        public void InitaliseTestObjects()
        {
            EndDateForCollaboration = DateTime.UtcNow.AddDays(2);
            SetUpRevision();
            SetUpCollaborators();
            SetUpMockCollaborationRepository();
            SetUpDocumentService();
        }

        /// <summary>
        /// Setsup the collaborators for the tests
        /// </summary>
        private void SetUpCollaborators()
        {
            Collaborators = new List<Collaborator>()
            {
                CreateCollaborator(1, "Simon", "Green", CollaborationRight.Read),
            };
        }

        /// <summary>
        /// Sets up the revision for tests
        /// </summary>
        private void SetUpRevision()
        {
            var revisionMock = RevisionModels.GetValidRevisionMock();
            revisionMock.Setup(r => r.Document)
                .Returns(new Paper("TDL-GBR-M13-IP03", null, null, 1)
                { Title = "Wind and the Willows" });
            Revision = revisionMock.Object;
            Revision.SetToDraft();
        }

        /// <summary>
        /// Sets up mock collaboration repository for use in tests
        /// </summary>
        private void SetUpMockCollaborationRepository()
        {
            var mockDbTransaction = new Mock<ITransaction>();
            mockDbTransaction.Setup(t => t.Commit());
            mockDbTransaction.Setup(t => t.Rollback());
            MockDocumentCollaborationRepository = new Mock<GenericRepository<DocumentCollaboration>>();
            MockDocumentCollaborationRepository.Setup(service => service.BeginTransaction())
                .Returns(mockDbTransaction.Object);
            MockDocumentCollaborationRepository.Setup(repo => repo.Save(It.IsAny<DocumentCollaboration>()));
        }

        /// <summary>
        /// Sets up the document service for use in tests
        /// </summary>
        private void SetUpDocumentService()
        {
            var unitOfWorkMock = new Mock<UnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.GetRepository<DocumentCollaboration>())
                .Returns(MockDocumentCollaborationRepository.Object);

            MockNotificationService = new Mock<INotificationService>();

            MockNotificationService.Setup(
                service => service.SendNotification(It.IsAny<User>(), It.IsAny<Group>(), It.IsAny<Notification.Categories>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()));

            var mockLogger = new Mock<ILogger>();
            DocumentsService = new DocumentsService(unitOfWorkMock.Object, MockNotificationService.Object, mockLogger.Object);
        }

        /// <summary>
        /// Factory method to create a collaborator for use in tests
        /// </summary>
        /// <param name="firstName"></param>
        /// <param name="surname"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        private Collaborator CreateCollaborator(int id, string firstName, string surname, CollaborationRight right)
        {
            return new Collaborator(new User(id)
            {
                FirstName = firstName,
                LastName = surname
            }, right);
        }

        /// <summary>
        /// Example returned model representative of the Get Document Collaboration repository
        /// </summary>
        /// <returns>Returns a Mocked example Model of a list of <see cref="DocumentCollaboration"/></returns>
        private IEnumerable<DocumentCollaboration> GetExpiredCollaborations()
        {
            var classification = new Classification("Test Classification", true);
            var releasability  = new Releasability("Test Releasability");
            var revision       = new Revision(It.IsAny<int>(),
                                 new Meeting(It.IsAny<int>(),
                                 new DateTime(2015, 1, 2), 
                                 new DateTime(2015, 3, 4), It.IsAny<Group>()), classification, releasability, It.IsAny<Document>());

            revision.SetToUnderCollaboration();

            var expiredCollaborations = new List<DocumentCollaboration>
            {
                new DocumentCollaboration(It.IsAny<DateTime>(), revision)
            };
            return expiredCollaborations;
        }

        /// <summary>
        /// Ensure that the collaboration object constructed by the service has set the collaboration to end at the end of the day
        /// </summary>
        [TestMethod]
        public void StartCollaboration_DocumentCollaborationTargetEndDateCorrect_TargetEndDateTimeSetToEndOfDay()
        {
            var collaboration = DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators);

            Assert.AreEqual(EndDateForCollaboration, collaboration.TargetEndDate);
        }

        /// <summary>
        /// Ensure that collaboration setup on a document has been set up with provided revision
        /// </summary>
        [TestMethod]
        public void StartCollaboration_DocumentCollaborationDocumentSet_RevisionSetToProvidedDocument()
        {
            var collaboration = DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators);

            Assert.AreEqual(Revision, collaboration.Revision);
        }

        /// <summary>
        /// Ensure state of revision has been updated to under collaboration
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureRevisionStateChanged_RevisionStateChangedToUnderCollaboration()
        {
            var collaboration = DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators);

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
                DocumentsService.StartCollaboration(EndDateForCollaboration, null, Collaborators);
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
            bool saveMethodCalled = false;
            MockDocumentCollaborationRepository.Setup(repo => repo.Save(It.IsAny<DocumentCollaboration>()))
                .Callback(() => saveMethodCalled = true);

            DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators);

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
                DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, null);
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
                DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, collaborators);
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
                DocumentsService.StartCollaboration(badDate, Revision, Collaborators);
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
            var collaboration = DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators);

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
                DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, badCollaboratorList);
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
            var collaborator = Collaborators.First();
            bool sendNotificationCollaboratorCalled = false;

            string messageContent = String.Format(@"You've been invited to collaborate on document: {0}. Collaboration on this document will end on the {1}. You have been allocated Read only access to the document.",
                Revision.Document.DocumentNumber, EndDateForCollaboration.ToLongDateString());

            MockNotificationService.Setup(service => service.SendNotification(collaborator.User, Revision.Meeting.Group, Notification.Categories.Action,
                messageContent, "Documents", "Document", Revision.Document.Id))
                .Callback(() => sendNotificationCollaboratorCalled = true);

            DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators);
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

            MockNotificationService.Setup(service => service.SendNotification(It.IsAny<User>(), It.IsAny<Group>(), It.IsAny<Notification.Categories>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
                .Callback(() => notificationCallCount++);

            DocumentsService.StartCollaboration(EndDateForCollaboration, Revision, Collaborators);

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
                repo => repo.Get(It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(), It.IsAny<bool>()))
                .Returns(expiredCollaborations);

            DocumentsService.EndElapsedCollaborations();

            Assert.AreEqual(RevisionStatus.Draft, expiredCollaborations.First().Revision.Status);
        }



    }
}
