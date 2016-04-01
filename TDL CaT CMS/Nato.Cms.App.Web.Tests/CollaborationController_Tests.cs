using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.App.Web.Tests.JsonResultModels;
using Nato.Cms.App.Web.Tests.TestShared;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CollaborationController"/>.
    /// </summary>
    [TestClass]
    public class CollaborationController_Tests : DocumentsServiceBase
    {
        private bool callback;

        [TestInitialize]
        public void Initialize()
        {
            callback = false;
        }

        /// <summary>
        /// Get a <see cref="CollaborationController"/> for use within a test.
        /// Other repositories can be passed in
        /// </summary>
        /// <typeparam name="TEntity">Domain model that exists in the database</typeparam>
        /// <param name="repository">Pipeline to the database</param>
        /// <returns>Returns a <see cref="CollaborationController"/> with Mocked objects.</returns>
        private CollaborationController GetMockedCollaborationsController<TEntity>(
            GenericRepository<TEntity> repository)
            where TEntity : DataStoreEntityBase
        {
            var mockedDocumentRepository = new Mock<GenericRepository<Document>>();
            mockedDocumentRepository.Setup(setup => setup.Get(It.IsAny<int>()))
                .Returns(GetMockedDocument())
                .Callback(() => callback = true);

            var mockContext = MockPermissionObjectsHelper.GetMockUnitOfWork();
            mockContext.RegisterMockRepository(repository);
            mockContext.RegisterMockRepository(mockedDocumentRepository.Object);
            return GetCollaborationController(mockContext);
        }

        /// <summary>
        /// Get a document for use in Mocks.
        /// </summary>
        /// <returns>With expired collaborations</returns>
        private Document GetMockedDocument()
        {
            var nation = new Nation("UK", 1);

            var document = new ChangeProposal(
                It.IsAny<string>(),
                nation,
                It.IsAny<ConfigurationItem>(),
                It.IsAny<int>(),
                It.IsAny<CapabilityTeamDocumentType>(),
                789);

            var meeting = new Meeting(
                1234,
                new DateTime(2015, 1, 2),
                new DateTime(2015, 2, 3),
                GroupModels.GetValidGroup());

            var classification = new Classification("Test Classification", true);

            var releasability = new Releasability("Test Releasability");

            document.NewRevision(meeting, classification, releasability);

            document.Revisions.FirstOrDefault().Collaborations = GetExpiredCollaborations().ToList();

            document.Revisions.FirstOrDefault().SetToUnderCollaboration();

            return document;
        }

        /// <summary>
        /// Get a <see cref="CollaborationController"/> for use within a test.
        /// </summary>
        /// <returns>Returns a <see cref="CollaborationController"/> with Mocked objects.</returns>
        private CollaborationController GetMockedCollaborationsController()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            return GetCollaborationController(mockContext);
        }

        /// <summary>
        /// Builds a <see cref="CollaborationController"/> with a mocked context
        /// </summary>
        /// <param name="mockContext">Mocked Unit of Work</param>
        /// <returns>Returns a mocked Collaboration Controller</returns>
        private CollaborationController GetCollaborationController(Mock<UnitOfWork> mockContext)
        {
            var mockMembership = new Mock<IMembershipService>();
            mockMembership.Setup(m => m.GetUser())
                .Returns(UserMocks.GetMockMembershipUser());

            var collaborationController = new CollaborationController(
                MockObject.Get<ILogger>(),
                mockContext.Object,
                MockObject.Get<INotificationService>(),
                mockMembership.Object,
                MockObject.Get<IProfileService>(),
                MockObject.Get<IImsHeaderLogoService>(),
                MockObject.Get<IGroupLogoService>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref collaborationController);

            return collaborationController;
        }

        /// <summary>
        /// Simple test.
        /// Collaboration Controller contains a method for ending any elapsed collaborations
        /// </summary>
        [TestMethod]
        public void EndElapsedCollaborations_HasMethod_DoesNotThrowAnyExceptions()
        {
            MockDocumentCollaborationRepository.Setup(
                repo =>
                    repo.Get(
                        It.IsAny<Expression<Func<DocumentCollaboration, bool>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<bool>()))
                .Throws(new ApplicationException());

            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            try
            {
                controller.EndElapsedCollaborations();
            }
            catch (ApplicationException)
            {
                Assert.Fail("Exceptions was not handled");
            }
        }

        /// <summary>
        /// Stop all collaborations for a given document. Check that the Revision is set back to draft
        /// </summary>
        [TestMethod]
        public void Stop_GetsDocument_SetsCallbackToTrue()
        {
            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            controller.Stop(It.IsAny<int>());

            Assert.IsTrue(callback);
        }

        /// <summary>
        /// Ensure that on a successful stop collaboration that the user is returned back to the document page
        /// </summary>
        [TestMethod]
        public void Stop_OnSuccess_ReturnsBackToDocumentPage()
        {
            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            var result = controller.Stop(It.IsAny<int>());

            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        }

        /// <summary>
        /// Ensure that on re-direct, that the correct document number is returned
        /// </summary>
        [TestMethod]
        public void Stop_OnSuccess_RedirectsWithDocumentId()
        {
            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            var result = controller.Stop(1234);

            Assert.AreEqual(1234, result.RouteValues.Values.First());
        }

        /// <summary>
        /// Test that if a collaboration is ended twice just return to the documents page anyway
        /// </summary>
        [TestMethod]
        public void Stop_OnFailure_ReturnsToDocumentPage()
        {
            // Causes a null reference exception
            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            var result = controller.Stop(It.IsAny<int>());

            Assert.IsInstanceOfType(result, typeof(RedirectToRouteResult));
        }

        /// <summary>
        /// Ensure that if the problem is within the document service, that the exception is handled to
        /// return an error page rather than the document page
        /// </summary>
        [TestMethod]
        public void Stop_OnDocumentServiceFailure_ApplicationExceptionThrown()
        {
            MockDocumentCollaborationRepository.Setup(repo => repo.Save(It.IsAny<DocumentCollaboration>()))
                .Throws(new ApplicationException());

            var controller = GetMockedCollaborationsController(MockDocumentCollaborationRepository.Object);

            try
            {
                controller.Stop(1234);
            }
            catch (ApplicationException)
            {
                // Nothing to do here, expected behavior was observed
            }
        }

        /// <summary>
        /// Test that searching for a collaborator returns the collaborator
        /// that is included within the community.
        /// </summary>
        [TestMethod]
        public void SearchForCollaborator_GivenDocument_ReturnsTheCorrectUserForCommunity()
        {
            // Declare objects required for testing.
            const int documentId = 123;
            const string userName = "Foo Bar";
            var accounts = new List<Account>
            {
                AccountModels.GetValidAccount()
            };

            var account = new Account(1)
            {
                Activated = true,
                Group = new CapabilityTeam("Test Capability Team")
            };

            var nation = NationModels.GetValidNation();
            var document = new ChangeProposal("TDL-SD-1428-P516-GBR-M13", nation, null, 1428, null, documentId);
            var revision = RevisionModels.GetValidRevisionWithDocument(document).Object;
            revision.Meeting = MeetingModels.GetValidMeeting();
            var community = CommunityModels.GetValidCommunity();
            community.IsNatoCommunity = true;
            revision.Releasability.Communities = new List<Community>() { community };
            revision.Releasability.Nations = new List<Nation>() { new Nation("Test Nation", 6666) };
            revision.SetToDraft();
            document.Revisions.Add(revision);

            // Setup mock repositories and controller.
            var mockRepositories = UnitOfWorkMocker.MockUnitOfWork();
            var mockAccountRepository = new Mock<GenericRepository<Account>>(MockBehavior.Loose);
            var mockDocumentRepository = new Mock<GenericRepository<Document>>();
            mockDocumentRepository.Setup(repository => repository.Get(documentId))
                .Returns(document);
            mockRepositories.RegisterMockRepository(mockDocumentRepository.Object);
            mockRepositories.RegisterMockRepository(UnitOfWorkMocker.MockUserSetup(account).Object);
            mockAccountRepository.Setup(repository => repository.Get(It.IsAny<bool>()))
                .Returns(accounts);
            mockRepositories.RegisterMockRepository(mockAccountRepository.Object);
            var collaborationController = GetCollaborationController(mockRepositories);

            // Retrieve JSON from controller action.
            var json = collaborationController.SearchForCollaborator(123, userName);

            // Deserialize JSON result and Assert.
            var results = new JavaScriptSerializer().Deserialize<CollaboratorsJsonResult[]>(Json.Encode(json.Data));
            Assert.AreEqual(userName, results.First().Name);
        }
    }
}