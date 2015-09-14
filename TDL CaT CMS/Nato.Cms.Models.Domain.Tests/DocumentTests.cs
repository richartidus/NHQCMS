using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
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
            Group = new Group(1, "TDL CaT");
            Meeting = new Meeting(13, DateTime.Now, DateTime.Now.AddDays(1), Group, 1);
            Classification = new Classification("Unclassified", true, 1);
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
            //TDL-SD-1428-P516-GBR-M13-R0
            var draftChangeProposal = CreateChangeProposal();
            AddDraftRevisionToDocument(draftChangeProposal,0);           
            DocumentsUnderTest.Add(new Tuple<Document, string>(draftChangeProposal, "TDL-SD-1428-P516-GBR-M13-R0"));

            //TDL-GBR-M13-IP01-Test Document
            var draftInformationPaper = CreateInformationPaper();
            AddDraftRevisionToDocument(draftInformationPaper,0);           
            DocumentsUnderTest.Add(new Tuple<Document, string>(draftInformationPaper, "TDL-GBR-M13-IP01-Test Document"));

            //TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var draftCommentSheet = CreateCommentSheet();
            AddDraftRevisionToDocument(draftCommentSheet,0);
            DocumentsUnderTest.Add(new Tuple<Document, string>(draftCommentSheet,"TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13"));
        }

        /// <summary>
        /// Creates comment sheet document for use in tests
        /// </summary>
        /// <returns>New comment sheet</returns>
        private static CommentSheet CreateCommentSheet()
        {
            return new CommentSheet("TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13", null, null);
        }

        /// <summary>
        /// Creates information paper 
        /// </summary>
        /// <returns>New information paper</returns>
        private static Paper CreateInformationPaper()
        {
            var newPaper = new Paper("TDL-GBR-M13-IP01", null, null) {Title = "Test Document"};
            return newPaper;
        }

        /// <summary>
        /// Creates a change proposal document
        /// </summary>
        /// <returns>New change proposal document</returns>
        private static ChangeProposal CreateChangeProposal()
        {
            return new ChangeProposal("TDL-SD-1428-P516-GBR-M13", null, null, 1428, null);
        }

        /// <summary>
        /// Helper method that adds a revision to the supplied document
        /// </summary>
        /// <param name="document">Document to add revision for</param>
        /// <param name="revisionNumber">Revision number of the new revision</param>
        private void AddDraftRevisionToDocument(Document document, int revisionNumber)
        {
            var newRevision = CreateRevision(revisionNumber);
            newRevision.SetToDraft();
            document.Revisions.Add(newRevision);
        }

        /// <summary>
        /// Factory method that creates a revision
        /// </summary>
        /// <param name="revisionNumber">Number of the revision</param>
        /// <returns>New revision</returns>
        private Revision CreateRevision(int revisionNumber)
        {
            return new Revision(revisionNumber, Meeting, Classification, Releasability);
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
        /// Initializes the draft zero documents list for the tests
        /// </summary>
        private void InitialiseDocumentsUnderTestForPublishedDocumentWithDraftRevisionTest()
        {
            DocumentsUnderTest = new List<Tuple<Document, string>>();
        
            //TDL-SD-1428-P516-GBR-M13-R0
            var publishedChangeProposal = CreateChangeProposal();
            AddPublishedRevisionToDocument(publishedChangeProposal,0);
            AddDraftRevisionToDocument(publishedChangeProposal,1);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedChangeProposal, "TDL-SD-1428-P516-GBR-M13-R0"));

            //TDL-GBR-M13-IP01-Test Document
            var publishedInformationPaper = CreateInformationPaper();
            AddPublishedRevisionToDocument(publishedInformationPaper,0);            
            AddDraftRevisionToDocument(publishedInformationPaper,1);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedInformationPaper, "TDL-GBR-M13-IP01-Test Document"));

            //TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var publishedCommentSheet = CreateCommentSheet();
            AddPublishedRevisionToDocument(publishedCommentSheet, 0);
            AddDraftRevisionToDocument(publishedCommentSheet,1);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedCommentSheet,
                "TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13"));
        }

        /// <summary>
        /// Adds a published revision to the document 
        /// </summary>
        /// <param name="document">Document to add revision to</param>
        /// <param name="revisionNumber">Revision number of the published revision</param>
        private void AddPublishedRevisionToDocument(Document document, int revisionNumber)
        {
            AddPublishedRevisionToDocument(document,revisionNumber,DateTime.Now);
        }

        /// <summary>
        /// Adds a published revision to the document
        /// </summary>
        /// <param name="document">Document to add revision to</param>
        /// <param name="revisionNumber">Revision number of revision</param>
        /// <param name="approvedTime">Time revision was approved</param>
        private void AddPublishedRevisionToDocument(Document document, int revisionNumber, DateTime approvedTime)
        {
            var newRevision = CreateRevision(revisionNumber);
            newRevision.SetToApproved(approvedTime);
            document.Revisions.Add(newRevision);
        }

        /// <summary>
        /// Ensure that users 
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
            //TDL-SD-1428-P516-GBR-M13-R0
            var publishedChangeProposal = CreateChangeProposal();
            AddPublishedRevisionToDocument(publishedChangeProposal,0);
            AddPublishedRevisionToDocument(publishedChangeProposal, 1, DateTime.Now.AddMinutes(5));
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedChangeProposal, "TDL-SD-1428-P516-GBR-M13-R1"));

            //TDL-GBR-M13-IP01-Test Document
            var publishedInformationPaper = CreateInformationPaper();
            AddPublishedRevisionToDocument(publishedInformationPaper,0);
            AddPublishedRevisionToDocument(publishedInformationPaper,1,DateTime.Now.AddMinutes(5));
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedInformationPaper, "TDL-GBR-M13-IP01-Test Document-R1"));

            //TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var publishedCommentSheet = CreateCommentSheet();
            AddPublishedRevisionToDocument(publishedCommentSheet,0);
            AddPublishedRevisionToDocument(publishedCommentSheet,1,DateTime.Now.AddMinutes(5));
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedCommentSheet,
                "TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13-R1"));
        }

    }
}
