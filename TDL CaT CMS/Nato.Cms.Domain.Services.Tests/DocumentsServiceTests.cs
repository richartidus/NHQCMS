using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        /// Document collaboration mock used by the document service.
        /// </summary>
        private Mock<GenericRepository<DocumentCollaboration>> MockDocumentCollaborationRepository { get; set; }

        /// <summary>
        /// Initialise tests
        /// </summary>
        [TestInitialize]
        public void InitaliseTestObjects()
        {
            EndDateForCollaboration =new DateTime(2015, 6, 25);
            Revision =RevisionModels.GetValidRevision();
            Revision.SetToDraft();
            MockDocumentCollaborationRepository = new Mock<GenericRepository<DocumentCollaboration>>();
            
            
            var unitOfWorkMock = new Mock<UnitOfWork>();
            unitOfWorkMock.Setup(unitOfWork => unitOfWork.GetRepository<DocumentCollaboration>())
                .Returns(MockDocumentCollaborationRepository.Object);

            MockDocumentCollaborationRepository.Setup(repo => repo.Save(It.IsAny<DocumentCollaboration>()));

            DocumentsService = new DocumentsService(unitOfWorkMock.Object);
        }

        /// <summary>
        /// Ensure that the collaboration object constructed by the service has set the collaboration to end at the end of the day
        /// </summary>
        [TestMethod]
        public void StartCollaboration_DocumentCollaborationTargetEndDateCorrect_TargetEndDateTimeSetToEndOfDay()
        {                     
            var collaboration = DocumentsService.StartCollaboration(EndDateForCollaboration,Revision);
            
            Assert.AreEqual(EndDateForCollaboration, collaboration.TargetEndDate);
        }

        /// <summary>
        /// Ensure that collaboration setup on a document has been set up with provided revision
        /// </summary>
        [TestMethod]
        public void StartCollaboration_DocumentCollaborationDocumentSet_RevisionSetToProvidedDocument()
        {         
            var collaboration = DocumentsService.StartCollaboration(EndDateForCollaboration, Revision);

            Assert.AreEqual(Revision,collaboration.Revision);
        }

        /// <summary>
        /// Ensure state of revision has been updated to under collaboration
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureRevisionStateChanged_RevisionStateChangedToUnderCollaboration()
        {
            var collaboration = DocumentsService.StartCollaboration(EndDateForCollaboration, Revision);

            Assert.AreEqual(RevisionStatus.UnderCollaboration,collaboration.Revision.Status);
        }

        /// <summary>
        /// Ensure the revision for the collaboration cannot be set to null.
        /// </summary>
        [TestMethod]
        public void StartCollaboration_EnsureRevisionNotNull_ArgumentNullExceptionThrown()
        {
            try
            {
                DocumentsService.StartCollaboration(EndDateForCollaboration, null);
            }
            catch (ArgumentNullException)
            {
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
           
            DocumentsService.StartCollaboration(EndDateForCollaboration, Revision);

            Assert.IsTrue(saveMethodCalled);

        }

    }
}
