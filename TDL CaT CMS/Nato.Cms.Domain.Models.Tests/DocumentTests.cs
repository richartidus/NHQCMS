using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests that derived classes of documents can be run through
    /// </summary>
    [TestClass]
    public class DocumentTests
    {
        /// <summary>
        /// Documents with being evaluated in a unit test
        /// </summary>
        private List<Tuple<Document, string>> DocumentsUnderTest { get; set; }

        /// <summary>
        /// Group used in the tests
        /// </summary>
        private Group Group { get; set; }

        /// <summary>
        /// Meeting used within the tests
        /// </summary>
        private Meeting Meeting { get; set; }

        /// <summary>
        /// Classification used within tests
        /// </summary>
        private Classification Classification { get; set; }

        /// <summary>
        /// Releasability used within tests
        /// </summary>
        private Releasability Releasability { get; set; }

        /// <summary>
        /// Initializes default data used through out tests
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            DocumentsUnderTest = new List<Tuple<Document, string>>();
            Group = new Group("TDL CaT", 1);
            Meeting = new Meeting(13, DateTime.Now, DateTime.Now.AddDays(1), Group, 1);
            Classification = new Classification("Unclassified", 1);
            Releasability = new Releasability("NATO", 1);
        }

        /// <summary>
        /// Asserts that the number for a document when in draft is correct
        /// </summary>
        [TestMethod]
        public void DocumentNumber_DraftDocumentRevisionZeroHaveNumber_Test()
        {
            InitialiseDocumentsUnderTestForDraftDocumentsTest();
            ValidateDocumentsUnderTest();
        }

        /// <summary>
        /// Runs through the documents under test and ensures the expected name is the same as the actual name
        /// </summary>
        private void ValidateDocumentsUnderTest()
        {
            foreach (var tuple in DocumentsUnderTest)
            {
                Assert.AreEqual(tuple.Item2, tuple.Item1.DocumentNumber);
            }
        }

        /// <summary>
        /// Initializes the draft zero documents list for the tests
        /// </summary>
        private void InitialiseDocumentsUnderTestForDraftDocumentsTest()
        {
            // TDL-SD-1428-P516-GBR-M13-R0
            var draftChangeProposal = SetUpNewChangeProposalToBeUnderTest("TDL-SD-1428-P516-GBR-M13-R0");
            AddDraftRevisionToDocument(draftChangeProposal);

            // TDL-GBR-M13-IP01-Test Document
            var draftInformationPaper = SetUpNewInformationPaperToBeUnderTest("TDL-GBR-M13-IP01-Test Document");
            AddDraftRevisionToDocument(draftInformationPaper);

            // TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var draftCommentSheet = SetUpNewCommentSheetToBeUnderTest("TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13");
            AddDraftRevisionToDocument(draftCommentSheet);
        }

        /// <summary>
        /// Creates comment sheet document for use in tests
        /// </summary>
        /// <returns>New comment sheet</returns>
        private static CommentSheet CreateCommentSheet()
        {
            return new CommentSheet("TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13", null, null, GroupModels.GetValidGroup());
        }

        /// <summary>
        /// Creates information paper
        /// </summary>
        /// <returns>New information paper</returns>
        private static Paper CreateInformationPaper()
        {
            var newPaper = new Paper("TDL-GBR-M13-IP01", null, DocumentTypeModels.GetValidInformationPaperDocumentType(), GroupModels.GetValidGroup()) { Title = "Test Document" };
            return newPaper;
        }

        /// <summary>
        /// Setups a change proposal to be tested
        /// </summary>
        /// <param name="expectedValue">Value expected during the tests</param>
        /// <returns>Change proposal that was setup</returns>
        private ChangeProposal SetUpNewChangeProposalToBeUnderTest(string expectedValue)
        {
            var changeProposal = CreateChangeProposal();
            RegisterDocumentForTest(changeProposal, expectedValue);
            return changeProposal;
        }

        /// <summary>
        /// Setups a information to be under test
        /// </summary>
        /// <param name="expectedValue">Value expected during the tests</param>
        /// <returns>Information paper that was setup</returns>
        private Paper SetUpNewInformationPaperToBeUnderTest(string expectedValue)
        {
            var informationPaper = CreateInformationPaper();
            RegisterDocumentForTest(informationPaper, expectedValue);
            return informationPaper;
        }

        /// <summary>
        /// Set up a comment sheet to be used in tests
        /// </summary>
        /// <param name="expectedValue">Value expected during the tests</param>
        /// <returns>Comment sheet that was setup</returns>
        private CommentSheet SetUpNewCommentSheetToBeUnderTest(string expectedValue)
        {
            var commentSheet = CreateCommentSheet();
            RegisterDocumentForTest(commentSheet, expectedValue);
            return commentSheet;
        }

        /// <summary>
        /// Registers document in the Documents under test
        /// </summary>
        /// <param name="document">~Document to register</param>
        /// <param name="expectedValue">Expected value</param>
        private void RegisterDocumentForTest(Document document, string expectedValue)
        {
            DocumentsUnderTest.Add(new Tuple<Document, string>(document, expectedValue));
        }

        /// <summary>
        /// Creates a change proposal document
        /// </summary>
        /// <returns>New change proposal document</returns>
        private static ChangeProposal CreateChangeProposal()
        {
            return new ChangeProposal("TDL-SD-1428-P516-GBR-M13", null, null, 1428, null, GroupModels.GetValidGroup());
        }

        /// <summary>
        /// Helper method that adds a revision to the supplied document
        /// </summary>
        /// <param name="document">Document to add revision for</param>
        private void AddDraftRevisionToDocument(CapabilityTeamDocument document)
        {
            var newRevision = document.NewRevision(Meeting, Classification, Releasability);
            newRevision.SetToDraft();
        }

        /// <summary>
        /// Ensure that when a published document has a draft revision that the document number is hasn't changed
        /// </summary>
        [TestMethod]
        public void DocumentNumber_RevisionZeroDocumentWithDraftRevision_Test()
        {
            InitialiseDocumentsUnderTestForPublishedDocumentWithDraftRevisionTest();
            ValidateDocumentsUnderTest();
        }

        /// <summary>
        /// Test that assigning a related Ac322Document in the constructor associates the document correctly
        /// to the property
        /// </summary>
        [TestMethod]
        public void TestRelatedDocumentAc322()
        {
            var baseAc322Document = new Ac322Document(
                DateTime.UtcNow.Year,
                1,
                Ac322DocumentSubType.Document,
                new Community("Test Community", "TCOM", 0),
                new Group("Test Group", 1),
                new User(44),
                "FF",
                new Nation("Test Nation", 2),
                new ImsDocumentType("Type"));

            var ac322Document = new Ac322Document(
                DateTime.UtcNow.Year,
                2,
                Ac322DocumentSubType.Document,
                new Community("Test Community", "TCOM", 0),
                new Group("Test Group", 1),
                new User(44),
                "FF",
                new Nation("Test Nation", 2),
                new ImsDocumentType("Type"),
                0,
                baseAc322Document);
            Assert.AreEqual(baseAc322Document, ac322Document.RelatedDocument);
        }

        /// <summary>
        /// Test that not providing an extended Ac322 Documentassociates null with the property
        /// </summary>
        [TestMethod]
        public void TestBaseDocumentAc322()
        {
            var baseAc322Document = new Ac322Document(
                DateTime.UtcNow.Year,
                1,
                Ac322DocumentSubType.Document,
                new Community("Test Community", "TCOM", 0),
                new Group("Test Group", 1),
                new User(44),
                "FF",
                new Nation("Test Nation", 2),
                new ImsDocumentType("Type"));

            Assert.IsNull(baseAc322Document.RelatedDocument);
        }

        /// <summary>
        /// Initializes the draft zero documents list for the tests
        /// </summary>
        private void InitialiseDocumentsUnderTestForPublishedDocumentWithDraftRevisionTest()
        {
            DocumentsUnderTest = new List<Tuple<Document, string>>();

            // TDL-SD-1428-P516-GBR-M13-R0
            var publishedChangeProposal = SetUpNewChangeProposalToBeUnderTest("TDL-SD-1428-P516-GBR-M13-R0");
            AddPublishedRevisionToDocument(publishedChangeProposal, 0);
            AddDraftRevisionToDocument(publishedChangeProposal);

            // TDL-GBR-M13-IP01-Test Document
            var publishedInformationPaper = SetUpNewInformationPaperToBeUnderTest("TDL-GBR-M13-IP01-Test Document");
            AddPublishedRevisionToDocument(publishedInformationPaper, 0);
            AddDraftRevisionToDocument(publishedInformationPaper);

            // TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var publishedCommentSheet = SetUpNewCommentSheetToBeUnderTest("TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13");
            AddPublishedRevisionToDocument(publishedCommentSheet, 0);
            AddDraftRevisionToDocument(publishedCommentSheet);
        }

        /// <summary>
        /// Adds a published revision to the document
        /// </summary>
        /// <param name="document">Document to add revision to</param>
        /// <param name="revisionNumber">Revision number of the published revision</param>
        private void AddPublishedRevisionToDocument(CapabilityTeamDocument document, int revisionNumber)
        {
            AddPublishedRevisionToDocument(document, DateTime.Now);
        }

        /// <summary>
        /// Adds a published revision to the document
        /// </summary>
        /// <param name="document">Document to add revision to</param>
        /// <param name="approvedTime">Time revision was approved</param>
        private void AddPublishedRevisionToDocument(CapabilityTeamDocument document, DateTime approvedTime)
        {
            var newRevision = document.NewRevision(Meeting, Classification, Releasability);
            newRevision.SetToApproved(approvedTime);
        }

        /// <summary>
        /// Ensure that document numbers are correct when a document contains multiple published revisions
        /// </summary>
        [TestMethod]
        public void DocumentNumber_MultiplePublishedRevisions_Test()
        {
            InitialiseDocumentsUnderTestForMultiplePublishedRevisions();
            ValidateDocumentsUnderTest();
        }

        /// <summary>
        /// Initializes the draft zero documents list for the tests
        /// </summary>
        private void InitialiseDocumentsUnderTestForMultiplePublishedRevisions()
        {
            // TDL-SD-1428-P516-GBR-M13-R0
            var publishedChangeProposal = SetUpNewChangeProposalToBeUnderTest("TDL-SD-1428-P516-GBR-M13-R1");
            AddPublishedRevisionToDocument(publishedChangeProposal, 0);
            AddPublishedRevisionToDocument(publishedChangeProposal, DateTime.Now.AddMinutes(5));

            // TDL-GBR-M13-IP01-Test Document
            var publishedInformationPaper = SetUpNewInformationPaperToBeUnderTest("TDL-GBR-M13-IP01-R1-Test Document");
            AddPublishedRevisionToDocument(publishedInformationPaper, 0);
            AddPublishedRevisionToDocument(publishedInformationPaper, DateTime.Now.AddMinutes(5));

            // TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var publishedCommentSheet = SetUpNewCommentSheetToBeUnderTest("TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13-R1");
            AddPublishedRevisionToDocument(publishedCommentSheet, 0);
            AddPublishedRevisionToDocument(publishedCommentSheet, DateTime.Now.AddMinutes(5));
        }
    }
}
