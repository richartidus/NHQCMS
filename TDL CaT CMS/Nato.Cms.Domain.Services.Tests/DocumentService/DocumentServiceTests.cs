using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using DocumentEntityService = Nato.Cms.Domain.Services.DocumentService.DocumentService;

namespace Nato.Cms.Domain.Services.Tests.DocumentService
{
    /// <summary>
    /// Tests for the <see cref="DocumentEntityService"/>
    /// </summary>
    [TestClass]
    public class DocumentServiceTests
    {
        /// <summary>
        /// Mock <see cref="IDocumentRevisionService"/> for interaction with <see cref="Revision"/> entities in the sharepoint.
        /// </summary>
        private Mock<IDocumentRevisionService> _mockDocumentRevisionService;

        /// <summary>
        /// Mock <see cref="UnitOfWork"/> for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// A <see cref="User"/> with <see cref="Document"/>(s) checked out to them for use in tests.
        /// </summary>
        private User _checkOutUser;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mockUnitOfWork = new Mock<UnitOfWork>();
            _mockUnitOfWork.CallBase = true;
            var documents = new List<Document>()
            {
                DocumentModels.GetValidChangeProposal(1),
                DocumentModels.GetValidChangeProposal(2),
                DocumentModels.GetValidChangeProposal(3),
                DocumentModels.GetValidChangeProposal(4),
                DocumentModels.GetValidChangeProposal(5)
            };

            var revisions = new List<Revision>()
            {
                RevisionModels.GetValidRevision(),
                RevisionModels.GetValidRevision(),
                RevisionModels.GetValidRevision(),
                RevisionModels.GetValidRevision(),
                RevisionModels.GetValidRevision()
            };

            var mockDocumentRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Document>, Document>(documents.AsQueryable());
            _mockUnitOfWork.RegisterMockRepository(mockDocumentRepo.Object);
            _mockUnitOfWork.Setup(s => s.GetRepository<Document>()).Returns(mockDocumentRepo.Object);
            _mockUnitOfWork.Setup(s => s.GetRepository<Document>().UnderlyingDbSet(false)).Returns(documents.AsQueryable());
            _checkOutUser = UserModels.GetValidUserWithAccount(5);
            _mockDocumentRevisionService = new Mock<IDocumentRevisionService>();
            _mockDocumentRevisionService.Setup(s => s.GetAllCheckedOutToUser(_checkOutUser)).Returns(revisions.AsEnumerable());
            _mockDocumentRevisionService.Setup(s => s.DraftCheckedOut(It.IsAny<Revision>())).Returns(true);
            _mockDocumentRevisionService.Setup(s => s.DraftCheckedOutTo(It.IsAny<Revision>())).Returns(_checkOutUser);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DocumentEntityService"/>, given a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DocumentEntityService(null, _mockDocumentRevisionService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DocumentEntityService"/>, given a null <see cref="IDocumentRevisionService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullDocumentRevisionService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DocumentEntityService(_mockUnitOfWork.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentRevisionService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DocumentEntityService.GetCheckedOutDocumentsForUser(User)"/> given null, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GetCheckedOutDocumentsForUser_GivenNull_ThrowsArgumentNullException()
        {
            var service = GetInstantiatedService();
            try
            {
                var documents = service.GetCheckedOutDocumentsForUser(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DocumentEntityService.GetCheckedOutDocumentsForUser(User)"/> given a <see cref="User"/> that has <see cref="Document"/>(s) checked out to them, it returns the <see cref="Document"/>(s) checked out to them.
        /// </summary>
        [TestMethod]
        public void GetCheckedOutDocumentsForUser_GivenUserThatHasDocumentsCheckedOut_ReturnsDocuments()
        {
            var service = GetInstantiatedService();
            var documents = service.GetCheckedOutDocumentsForUser(_checkOutUser);
            Assert.AreEqual(5, documents.Count());
        }

        /// <summary>
        /// Ensures that when calling <see cref="DocumentEntityService.GetCheckedOutDocumentsForUser(User)"/> given a <see cref="User"/> that has no <see cref="Document"/>(s) checked out to them, it returns no <see cref="Document"/>s.
        /// </summary>
        [TestMethod]
        public void GetCheckedOutDocumentsForUser_GivenUserThatHasNoDocumentsCheckedOut_ReturnsNoDocuments()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var service = GetInstantiatedService();
            var documents = service.GetCheckedOutDocumentsForUser(user);
            Assert.AreEqual(0, documents.Count());
        }

        /// <summary>
        /// Gets an instantiated <see cref="DocumentEntityService"/> for use in tests.
        /// </summary>
        /// <returns>An instantiated <see cref="DocumentEntityService"/> for use in tests.</returns>
        private DocumentEntityService GetInstantiatedService()
        {
            return new DocumentEntityService(_mockUnitOfWork.Object, _mockDocumentRevisionService.Object);
        }
    }
}
