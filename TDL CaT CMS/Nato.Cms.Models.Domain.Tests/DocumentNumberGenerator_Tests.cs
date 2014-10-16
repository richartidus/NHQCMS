using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for <see cref="DocumentNumberGenerator"/> class
    /// </summary>
    [TestClass]
    public class DocumentNumberGeneratorTests
    {
        private static Group MakeGroup()
        {
            Group grp = new Group("TDLCaT") {DocumentPrefix = "TDL"};

            return grp;
        }

        /// <summary>
        /// Helper function that returns a configuration item for use in a test
        /// </summary>
        /// <returns></returns>
        private static ConfigurationItem CreateConfigurationItem()
        {
            var us = new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US" };

            var ci = new ConfigurationItem("STANAG 5501", "5501", us);
            return ci;
        }

        private const int Number = 3534;

        /// <summary>
        /// Test that Change Proposal Document Numbers are being generated correctly
        /// </summary>
        [TestMethod]
        public void GenerateChangeProposal_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string>{"Group","-","Relevancy","-","Number","-","ConfigurationItem","-","Nation","-","Meeting","-","Revision"};
            const DocumentRelevancy docRelevancy = DocumentRelevancy.SingleDocument;
            ConfigurationItem item = CreateConfigurationItem();
            Nation us = new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US" };
            Meeting meeting = new Meeting(1,DateTime.UtcNow.Date,DateTime.UtcNow.Date.AddDays(5),group,1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateChangeProposalDocumentNumber(docOrder, group, docRelevancy,item, us, meeting,Number,null);
            string expectedString = group.DocumentPrefix + "-" + DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(docRelevancy) + "-" + Number + "-" + item.Abbreviation + "-" +us.Abbreviation + "-M" + meeting.Number+"-"+1;

            Assert.AreEqual(docNumber,expectedString,"expected: "+expectedString+" returned: "+docNumber);
        }

        /// <summary>
        /// Test Working Paper Document Number Generation
        /// </summary>
        [TestMethod]
        public void GenerateWorkingPaper_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string>{"Group","-","Nation","-","Meeting","-","DocType","Number","-","Title"};
            Nation us = new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US" };
            Meeting meeting = new Meeting(1,DateTime.UtcNow.Date,DateTime.UtcNow.Date.AddDays(5),group,1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();
            const string title = "Testing";
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper","Working Paper","WP");

            string docNumber = docGenerator.GeneratePaperDocumentNumber(docOrder, group, us, meeting, title,docType,Number,null);
            string expectedString = group.DocumentPrefix + "-" + us.Abbreviation + "-M" + meeting.Number + "-"+ docType.Abbreviation + Number + "-" + title;
            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        /// <summary>
        /// Test Generic Document Number Generation
        /// </summary>
        [TestMethod]
        public void GenerateGenericPaper_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string> {"Title","DocType", "Year","Number"};
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP");
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateGenericDocumentNumber(docOrder, group,docType, Number);
            string expectedString = group.DocumentPrefix + docType.Abbreviation + "(" + DateTime.UtcNow.Year+")"+Number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateMinutesDocument_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string> { "Group","DocType", "Year","Number","Meeting" };
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP");
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateMinutesDocumentNumber(docOrder,group,docType,Number,meeting);
            string expectedString = group.DocumentPrefix + docType.Abbreviation + "(" + DateTime.UtcNow.Year + ")" + Number+"-"+meeting.Number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateRoMDocument_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string>{"Group","DocType","Year","Number","Meeting","Corrigendum"};
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP");
            const int corrigendum = 22;
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateRoMDocumentNumber(docOrder, group,meeting, docType, Number,null);
            string expectedString = group.DocumentPrefix + docType.Abbreviation + "(" + DateTime.UtcNow.Year + ")" + Number+"-"+meeting.Number;

            string docNumber2 = docGenerator.GenerateRoMDocumentNumber(docOrder, group,meeting, docType, Number, corrigendum);
            string expectedString2 = group.DocumentPrefix + docType.Abbreviation + "(" + DateTime.UtcNow.Year + ")" + Number + "-" + meeting.Number + "-COR" + corrigendum;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
            Assert.AreEqual(docNumber2, expectedString2, "expected: " + expectedString2 + " returned: " + docNumber2);
        }

        [TestMethod]
        public void GenerateHandoutDocument_Test()
        {
            Group group = MakeGroup();
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            List<string> docOrder = new List<string>{"DocType","-","Meeting","-","Number"};
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateHandoutDocumentNumber(docOrder, Number, meeting);
            string expectedString = "H" + "-" + meeting.Number + "-" + Number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateAgendaDocument_Test()
        {
            Group group = MakeGroup();
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            List<string> docOrder= new List<string>{"Group","DocType","Year","Number","Meeting","Revision"};
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP");
            DocumentFile docFile = new DocumentFile(meeting.Id,1,1,1,1) {RevisionNumber = 10};
            DocumentNumberGenerator docGenerator= new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateAgendaDocumentNumber(docOrder, group, docType,Number,meeting,docFile.RevisionNumber);
            string expectedString = group.DocumentPrefix + docType.Abbreviation + "(" +DateTime.UtcNow.Year + ")" + Number + "-" + meeting.Number + "-REV" + docFile.RevisionNumber;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateACThreeTwoTwoDcument_Test()
        {
            Group group = MakeGroup();
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP");
            List<string> docOrder = new List<string>{"Kind","(","Group",")","DocType","(","Year",")","Number"};
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateAcThreeTwoTwoDocumentNumber(docOrder, "AC/322", group, docType, Number);
            string expectedString = "AC/322(" + group.DocumentPrefix + ")" + docType.Abbreviation + "(" + DateTime.UtcNow.Year + ")" + Number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateChangeProposalCommentSheet_Test()
        {
            // generate the original documents number
            Group group = MakeGroup();
            List<string> docOrder = new List<string> { "Group", "-", "Relevancy", "-", "Number", "-", "ConfigurationItem", "-", "Nation", "-", "Meeting", "-", "Revision" };
            const DocumentRelevancy docRelevancy = DocumentRelevancy.SingleDocument;
            ConfigurationItem item = CreateConfigurationItem();
            Nation us = new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US" };
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();
            string docNumber = docGenerator.GenerateChangeProposalDocumentNumber(docOrder, group, docRelevancy, item, us, meeting, Number, null);

            Nation gbp = new Nation("Great Britain"){Abbreviation = "GBR",ShortAbbreviation = "GB"};
            List<string> commDocOrder = new List<string>{"DocNumber","-","Nation","-","DocType","-","Meeting"};
            string commentNumber = docGenerator.GenerateCommentSheetNumber(commDocOrder,docNumber, gbp, meeting);
            string expectedCommentNumber = docNumber + "-" + gbp.Abbreviation + "-" + "C" + "-" + meeting.Number;

            Assert.AreEqual(commentNumber, expectedCommentNumber, "expected: " + expectedCommentNumber + " returned: " + commentNumber);
        }
    }
}
