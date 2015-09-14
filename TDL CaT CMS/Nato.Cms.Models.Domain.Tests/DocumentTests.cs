using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        /// Asserts that the number for a document when in draft is correct
        /// </summary>
        [TestMethod]
        public void DocumentNumber_DraftDocumentRevisionZeroHaveNumber_Test()
        {
            InitialiseDocumentsUnderTestForDraftDocumentsTest();
            foreach (var tuple in DocumentsUnderTest)
            {
                Assert.AreEqual(tuple.Item2,tuple.Item1.DocumentNumber);
            }
        }

        /// <summary>
        /// Initializes the draft zero documents list for the tests
        /// </summary>
        private void InitialiseDocumentsUnderTestForDraftDocumentsTest()
        {
            DocumentsUnderTest = new List<Tuple<Document, string>>();
            var group = new Group(1, "TDL CaT");
            var meeting = new Meeting(13, DateTime.Now, DateTime.Now.AddDays(1), group, 1);
            var classification = new Classification("Unclassified", true, 1);
            var releasability = new Releasability("NATO", 1);


            //TDL-SD-1428-P516-GBR-M13-R0
            var draftChangeProposal = new ChangeProposal("TDL-SD-1428-P516-GBR-M13", null, null, 1428, null, 0);
            var changeProposalRevision = new Revision(0, meeting, classification, releasability, 1);
            changeProposalRevision.SetToDraft();
            draftChangeProposal.Revisions.Add(changeProposalRevision);
            DocumentsUnderTest.Add(new Tuple<Document, string>(draftChangeProposal, "TDL-SD-1428-P516-GBR-M13-R0"));

            //TDL-GBR-M13-IP01-Test Document
            var draftInformationPaper = new Paper("TDL-GBR-M13-IP01", null, null, 2);
            draftInformationPaper.Title = "Test Document";
            var informationPaperRevision = new Revision(0, meeting, classification, releasability, 0);
            informationPaperRevision.SetToDraft();
            draftInformationPaper.Revisions.Add(informationPaperRevision);
            DocumentsUnderTest.Add(new Tuple<Document, string>(draftInformationPaper, "TDL-GBR-M13-IP01-Test Document"));

            //TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var draftCommentSheet = new CommentSheet("TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13", null, null, 3);
            var commentSheetDraft = new Revision(0, meeting, classification, releasability, 4);
            commentSheetDraft.SetToDraft();
            draftCommentSheet.Revisions.Add(commentSheetDraft);
            DocumentsUnderTest.Add(new Tuple<Document, string>(draftCommentSheet,
                "TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13"));
        }

        /// <summary>
        /// Ensure that when a published document has a draft revision that the document number is hasn't changed
        /// </summary>
        [TestMethod]
        public void DocumentNumber_RevisionZeroDocumentWithDraftRevision_Test()
        {
            InitialiseDocumentsUnderTestForPublishedDocumentWithDraftRevisionTest();
            foreach (var tuple in DocumentsUnderTest)
            {
                Assert.AreEqual(tuple.Item2, tuple.Item1.DocumentNumber);
            }
        }



        /// <summary>
        /// Initializes the draft zero documents list for the tests
        /// </summary>
        private void InitialiseDocumentsUnderTestForPublishedDocumentWithDraftRevisionTest()
        {
            DocumentsUnderTest = new List<Tuple<Document, string>>();
            var group = new Group(1, "TDL CaT");
            var meeting = new Meeting(13, DateTime.Now, DateTime.Now.AddDays(1), group, 1);
            var classification = new Classification("Unclassified", true, 1);
            var releasability = new Releasability("NATO", 1);


            //TDL-SD-1428-P516-GBR-M13-R0
            var publishedChangeProposal = new ChangeProposal("TDL-SD-1428-P516-GBR-M13", null, null, 1428, null, 0);
            var changeProposalRevision = new Revision(0, meeting, classification, releasability, 1);
            changeProposalRevision.SetToApproved(DateTime.Now);

            var draftCPRevision = new Revision(1, meeting, classification, releasability, 10);
            draftCPRevision.SetToDraft();

            publishedChangeProposal.Revisions.Add(changeProposalRevision);
            publishedChangeProposal.Revisions.Add(draftCPRevision);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedChangeProposal, "TDL-SD-1428-P516-GBR-M13-R0"));

            //TDL-GBR-M13-IP01-Test Document
            var publishedInformationPaper = new Paper("TDL-GBR-M13-IP01", null, null, 2);
            publishedInformationPaper.Title = "Test Document";
            var informationPaperRevision = new Revision(0, meeting, classification, releasability, 0);
            informationPaperRevision.SetToApproved(DateTime.Now);

            var draftIPRevision = new Revision(1, meeting, classification, releasability, 11);
            draftIPRevision.SetToDraft();
            publishedInformationPaper.Revisions.Add(informationPaperRevision);
            publishedInformationPaper.Revisions.Add(draftIPRevision);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedInformationPaper, "TDL-GBR-M13-IP01-Test Document"));

            //TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var publishedCommentSheet = new CommentSheet("TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13", null, null, 3);
            var commentSheetDraft = new Revision(0, meeting, classification, releasability, 4);
            commentSheetDraft.SetToApproved(DateTime.Now);

            var draftCSRevision = new Revision(1, meeting, classification, releasability, 12);
            draftCSRevision.SetToDraft();
            publishedCommentSheet.Revisions.Add(commentSheetDraft);
            publishedCommentSheet.Revisions.Add(draftCSRevision);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedCommentSheet,
                "TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13"));
        }

        /// <summary>
        /// Ensure that users 
        /// </summary>
        [TestMethod]
        public void DocumentNumber_MultiplePublishedRevisions_Test()
        {
            InitialiseDocumentsUnderTestForMultiplePublishedRevisions();
            foreach (var tuple in DocumentsUnderTest)
            {
                Assert.AreEqual(tuple.Item2, tuple.Item1.DocumentNumber);
            }
        }

        /// <summary>
        /// Initializes the draft zero documents list for the tests
        /// </summary>
        private void InitialiseDocumentsUnderTestForMultiplePublishedRevisions()
        {
            DocumentsUnderTest = new List<Tuple<Document, string>>();
            var group = new Group(1, "TDL CaT");
            var meeting = new Meeting(13, DateTime.Now, DateTime.Now.AddDays(1), group, 1);
            var classification = new Classification("Unclassified", true, 1);
            var releasability = new Releasability("NATO", 1);


            //TDL-SD-1428-P516-GBR-M13-R0
            var publishedChangeProposal = new ChangeProposal("TDL-SD-1428-P516-GBR-M13", null, null, 1428, null, 0);
            var changeProposalRevision = new Revision(0, meeting, classification, releasability, 1);
            changeProposalRevision.SetToApproved(DateTime.Now);

            var draftCPRevision = new Revision(1, meeting, classification, releasability, 10);
            draftCPRevision.SetToApproved(DateTime.Now.AddMinutes(5));

            publishedChangeProposal.Revisions.Add(changeProposalRevision);
            publishedChangeProposal.Revisions.Add(draftCPRevision);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedChangeProposal, "TDL-SD-1428-P516-GBR-M13-R1"));

            //TDL-GBR-M13-IP01-Test Document
            var publishedInformationPaper = new Paper("TDL-GBR-M13-IP01", null, null, 2);
            publishedInformationPaper.Title = "Test Document";
            var informationPaperRevision = new Revision(0, meeting, classification, releasability, 0);
            informationPaperRevision.SetToApproved(DateTime.Now);

            var draftIPRevision = new Revision(1, meeting, classification, releasability, 11);
            draftIPRevision.SetToApproved(DateTime.Now.AddMinutes(5));
            publishedInformationPaper.Revisions.Add(informationPaperRevision);
            publishedInformationPaper.Revisions.Add(draftIPRevision);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedInformationPaper, "TDL-GBR-M13-IP01-Test Document-R1"));

            //TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13
            var publishedCommentSheet = new CommentSheet("TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13", null, null, 3);
            var commentSheetDraft = new Revision(0, meeting, classification, releasability, 4);
            commentSheetDraft.SetToApproved(DateTime.Now);

            var draftCSRevision = new Revision(1, meeting, classification, releasability, 12);
            draftCSRevision.SetToApproved(DateTime.Now.AddMinutes(5));
            publishedCommentSheet.Revisions.Add(commentSheetDraft);
            publishedCommentSheet.Revisions.Add(draftCSRevision);
            DocumentsUnderTest.Add(new Tuple<Document, string>(publishedCommentSheet,
                "TDL-SD-1428-P516-GBR-M13-R0-USA-C-M13-R1"));
        }

    }
}
