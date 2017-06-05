using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.DraftSubmissions;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    [TestClass]
    public class SubmissionsControllerTests
    {
        /// <summary>
        /// Ensure that the draft revision in the <see cref="GetDocumentsForUser()"/> list for user <see cref="GetMockedUser()"/> is returned
        /// </summary>
        [TestMethod]
        public void DraftSubmissions_ReturnsDraftDocumentsForUser_ListContainsCorrectDocument()
        {
            var controller = GetController();
            var documentsForTestUser = GetDocumentsForUser();

            var result = controller.DraftSubmissions() as ViewResult;
            var model = result.Model as DraftSubmissionsViewModel;

            Assert.IsTrue(model.YourDraftImsSubmissions.Where(r => r.Id == 123).Any());
        }

        /// <summary>
        /// Ensure that the Approval Pending (under review) revision in the <see cref="GetDocumentsForUser()"/> list for user <see cref="GetMockedUser()"/> is returned
        /// </summary>
        [TestMethod]
        public void DraftSubmissions_ReturnsDocumentsUnderReview_ListContainsCorrectDocument()
        {
            var controller = GetController();
            var documentsForTestUser = GetDocumentsForUser();

            var result = controller.DraftSubmissions() as ViewResult;
            var model = result.Model as DraftSubmissionsViewModel;

            Assert.IsTrue(model.YourDraftImsSubmissions.Where(r => r.Id == 456).Any());
        }

        /// <summary>
        /// Ensure that once a document has been accepted, that it no longer shows up in the list
        /// </summary>
        [TestMethod]
        public void DraftSubmissions_DoesNotReturnApprovedDocuments_ListContainsCorrectDocuments()
        {
            var controller = GetController();

            var result = controller.DraftSubmissions() as ViewResult;
            var model = result.Model as DraftSubmissionsViewModel;

            // Check that document 789 DOES NOT exist in the returned list
            Assert.IsFalse(model.YourDraftImsSubmissions.Where(r => r.Id == 789).Any());
        }

        /// <summary>
        /// A Mocked user to return <see cref="ImsDocument"/> for
        /// </summary>
        /// <returns><see cref="User"/> with Email of example@example.com</returns>
        private IEnumerable<User> GetMockedUser()
        {
            var returnValue = new List<User>();

            returnValue.Add(UserModels.GetValidUser(1234));

            return returnValue;
        }

        /// <summary>
        /// List of <see cref="ImsDocument"/> belonging to the user <see cref="GetMockedUser()"/>
        /// </summary>
        /// <returns>A single document in a list for the given user <see cref="GetMockedUser()"/></returns>
        private List<ImsDocument> GetDocumentsForUser()
        {
            var Ac322Documents = new List<ImsDocument>
            {
                new Ac322Document(
                    2015,
                    1234,
                    Ac322DocumentSubType.Notice,
                    new Community("test community", "tc", 456),
                    It.IsAny<Group>(),
                    GetMockedUser().FirstOrDefault(), // Make sure the user is the one used in the test
                    "test document number base",
                    It.IsAny<DocumentOwner>(),
                    It.IsAny<DocumentType>(),
                    123), // Id of the document
                new Ac322Document(
                    2015,
                    1234,
                    Ac322DocumentSubType.Notice,
                    new Community("test community", "tc", 456),
                    It.IsAny<Group>(),
                    GetMockedUser().FirstOrDefault(), // Make sure the user is the one used in the test
                    "test document number base",
                    It.IsAny<DocumentOwner>(),
                    It.IsAny<DocumentType>(),
                    456), // Id of the document
                new Ac322Document(
                    2015, // This document should not appear in any of the test!
                    1234,
                    Ac322DocumentSubType.Notice,
                    new Community("test community", "tc", 456),
                    It.IsAny<Group>(),
                    GetMockedUser().FirstOrDefault(), // Make sure the user is the one used in the test
                    "test document number base",
                    It.IsAny<DocumentOwner>(),
                    It.IsAny<DocumentType>(),
                    789) // Id of the document
            };

            // Set the revisions for each document
            foreach (var document in Ac322Documents)
            {
                var revision = document.NewRevision(
                    new Classification("test classification"),
                    new Releasability("Test Releasability"));

                if (document.Id == 123)
                {
                    revision.SetToDraft();
                }

                if (document.Id == 456)
                {
                    revision.SetToUnderReview();
                }

                if (document.Id == 789)
                {
                    revision.SetToApproved(DateTime.UtcNow);
                }
            }

            return Ac322Documents;
        }

        /// <summary>
        /// Get a mocked <see cref="SubmissionsController"/> controller
        /// </summary>
        /// <returns>A Mocked <see cref="SubmissionsController"/></returns>
        private SubmissionsController GetController()
        {
            // The unit of work
            var unitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            // Setup mocking for the document repository
            var docRepo = RepositoryMockingHelpers.GetEmptyMockedRepository<GenericRepository<Document>, Document>();
            unitOfWork.RegisterMockRepository(docRepo.Object);

            // Setup mocking for the Ims document repository
            var mockImsDocument = new Mock<GenericRepository<ImsDocument>>();
            mockImsDocument.Setup(ims => ims.Get(It.IsAny<bool>()))
                .Returns(GetDocumentsForUser());

            // Setup mocking for the User repository (used in the GetCurrentUser() call)
            var mockUserRepository = new Mock<GenericRepository<User>>();
            mockUserRepository.Setup(
                set => set.Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(GetMockedUser());

            // Add mock repositories to the unit of work
            unitOfWork.RegisterMockRepository(mockImsDocument.Object);
            unitOfWork.RegisterMockRepository(mockUserRepository.Object);
            var submissionController = new SubmissionsController(
                It.IsAny<ILogger>(),
                unitOfWork.Object);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref submissionController);

            return submissionController;
        }

    }
}
