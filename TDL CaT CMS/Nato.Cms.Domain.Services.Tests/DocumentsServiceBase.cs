using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Methods for mocking <see cref="DocumentsService"/>.
    /// </summary>
    public class DocumentsServiceBase
    {
        /// <summary>
        /// Gets or sets collaborators to use in tests.
        /// </summary>
        protected ICollection<Collaborator> Collaborators { get; set; }

        /// <summary>
        /// Gets or sets document collaboration mock used by the document service.
        /// </summary>
        protected Mock<GenericRepository<DocumentCollaboration>> MockDocumentCollaborationRepository { get; set; }

        /// <summary>
        /// Gets or sets common end date for use in tests.
        /// </summary>
        protected DateTime EndDateForCollaboration { get; set; }

        /// <summary>
        /// Gets or sets common revision for use in tests.
        /// </summary>
        protected Revision Revision { get; set; }

        /// <summary>
        /// Gets or sets mock notification service for use in tests.
        /// </summary>
        protected Mock<INotificationService> MockNotificationService { get; set; }

        /// <summary>
        /// Gets or sets common documents service for use in tests.
        /// </summary>
        protected DocumentsService DocumentsService { get; set; }

        /// <summary>
        /// Gets or sets the collaboration service for use in tests.
        /// </summary>
        protected IDocumentCollaborationService CollaborationService { get; set; }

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
        /// Sets up the revision for tests
        /// </summary>
        protected void SetUpRevision()
        {
            var revisionMock = RevisionModels.GetValidRevisionMock();

            var paper = new Paper("TDL-GBR-M13-IP03", null, DocumentTypeModels.GetValidWorkingPaperDocumentType(), GroupModels.GetValidGroup(), 1) { Title = "Wind and the Willows" };
            paper.Revisions.Add(revisionMock.Object);

            revisionMock.Setup(r => r.Document)
                .Returns(paper);
            Revision = revisionMock.Object;
            Revision.SetToDraft();
        }

        /// <summary>
        /// Setup the collaborators for the tests
        /// </summary>
        protected void SetUpCollaborators()
        {
            Collaborators = new List<Collaborator>()
            {
                CreateCollaborator(1, "Simon", "Green", CollaborationRight.Read),
            };
        }

        /// <summary>
        /// Sets up mock collaboration repository for use in tests
        /// </summary>
        protected void SetUpMockCollaborationRepository()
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
        protected void SetUpDocumentService()
        {
            var unitOfWorkMock = new Mock<UnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.GetRepository<DocumentCollaboration>())
                .Returns(MockDocumentCollaborationRepository.Object);

            unitOfWorkMock.Setup(
                repo => repo.GetRepository<User>().Get(It.IsAny<Expression<Func<User, bool>>>(), false, false))
                .Returns(new List<User> { new User(8) { SuperUser = true } });

            unitOfWorkMock.Setup(
                repo => repo.GetRepository<Account>().Get(It.IsAny<Expression<Func<Account, bool>>>(), false, false))
                .Returns(
                    new List<Account>
                    {
                        new Account() { Group = new Group("Test CT"), User = new User(8) { SuperUser = true } }
                    });

            MockNotificationService = new Mock<INotificationService>();

            MockNotificationService.Setup(
                service =>
                    service.SendNotification(
                        It.IsAny<User>(),
                        It.IsAny<Group>(),
                        It.IsAny<Notification.Categories>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<int>()));

            var mockLogger = new Mock<ILogger>();

            DocumentsService = new DocumentsService(
                unitOfWorkMock.Object,
                mockLogger.Object,
                new Mock<IImsHeaderLogoFileService>().Object,
                new Mock<IGroupLogoService>().Object,
                new Mock<IDocumentRevisionService>().Object);

            CollaborationService = new DocumentCollaborationService(
                unitOfWorkMock.Object,
                new CollaborationMailSender(MockNotificationService.Object, new Mock<IUrlService>().Object),
                mockLogger.Object,
                new Mock<IAccountService>().Object);
        }

        /// <summary>
        /// Factory method to create a collaborator for use in tests
        /// </summary>
        /// <param name="id">Id of the User that is a collaborator.</param>
        /// <param name="firstName">First name of the user.</param>
        /// <param name="surname">Last name of the user.</param>
        /// <param name="right">Users rights on the collaboration.</param>
        /// <returns>Created collaborator.</returns>
        protected Collaborator CreateCollaborator(int id, string firstName, string surname, CollaborationRight right)
        {
            return new Collaborator(
                new User(id)
                {
                    FirstName = firstName,
                    LastName = surname,
                    NatoRankTitle = NatoRankTitleModels.GetValidTitle(),
                    Nationality = new Nation("United Kingdom"),
                    Accounts = CreateAccounts()
                },
                right);
        }

        /// <summary>
        /// Factory method to create a list of <see cref="Account"/>s for use in tests.
        /// </summary>
        /// <returns>A list of <see cref="Account"/>s.</returns>
        protected ICollection<Account> CreateAccounts()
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

            return accounts;
        }

        /// <summary>
        /// Example returned model representative of the Get Document Collaboration repository
        /// </summary>
        /// <returns>Returns a Mocked example Model of a list of <see cref="DocumentCollaboration"/></returns>
        protected IEnumerable<DocumentCollaboration> GetExpiredCollaborations()
        {
            var classification = new Classification("Test Classification");
            var releasability = new Releasability("Test Releasability");
            var group = new Group("Test Group");
            var document = new ChangeProposal(
                It.IsAny<string>(),
                It.IsAny<DocumentOwner>(),
                It.IsAny<ConfigurationItem>(),
                It.IsAny<int>(),
                It.IsAny<CapabilityTeamDocumentType>(),
                GroupModels.GetValidGroup(),
                1234);
            var revision = new Revision(
                It.IsAny<int>(),
                new Meeting(
                    It.IsAny<int>(),
                    new DateTime(2015, 1, 2),
                    new DateTime(2015, 3, 4),
                    group),
                classification,
                releasability,
                document);
            document.Revisions.Add(revision);

            revision.SetToUnderCollaboration();

            // Create a document collaboration
            var documentCollaboration = new DocumentCollaboration(It.IsAny<DateTime>(), revision, UserModels.GetValidUser());

            // Add the document collaboration to the list of expired document collaborations
            var expiredCollaborations = new List<DocumentCollaboration>
            {
                new DocumentCollaboration(It.IsAny<DateTime>(), revision, UserModels.GetValidUser(), 1),
                new DocumentCollaboration(It.IsAny<DateTime>(), revision, UserModels.GetValidUser(), 2),
                new DocumentCollaboration(It.IsAny<DateTime>(), revision, UserModels.GetValidUser(), 3)
            };

            // Add collaborator to each collaboration.
            expiredCollaborations.ForEach(collaboration => collaboration.Collaborators.Add(new Collaborator(It.IsAny<User>(), CollaborationRight.ReadWrite)));

            return expiredCollaborations;
        }
    }
}
