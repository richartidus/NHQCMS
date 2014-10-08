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

        /// <summary>
        /// Test that Change Proposal Document Numbers are being generated correctly
        /// </summary>
        [TestMethod]
        public void GenerateChangeProposal_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string>{"Group","Relevancy","Number","ConfigurationItem","Nation","Meeting","Revision"};
            const DocumentRelevancy docRelevancy = DocumentRelevancy.SingleDocument;
            const int number = 1;
            ConfigurationItem item = CreateConfigurationItem();
            Nation us = new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US" };
            Meeting meeting = new Meeting(1,DateTime.UtcNow.Date,DateTime.UtcNow.Date.AddDays(5),group,1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateChangeProposalDocumentNumber(docOrder, group, docRelevancy,item, us, meeting,number,null);
            string expectedString = group.DocumentPrefix + "-" + DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(docRelevancy) + "-" + number + "-" + item.Abbreviation + "-" +us.Abbreviation + "-M" + meeting.Number+"-"+1;

            Assert.AreEqual(docNumber,expectedString,"expected: "+expectedString+" returned: "+docNumber);
        }

        /// <summary>
        /// Test Working Paper Document Number Generation
        /// </summary>
        [TestMethod]
        public void GenerateWorkingPaper_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string>{"Group","Nation","Meeting","Number","Title"};
            Nation us = new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US" };
            Meeting meeting = new Meeting(1,DateTime.UtcNow.Date,DateTime.UtcNow.Date.AddDays(5),group,1);
            const int number = 1;
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();
            const string title = "Testing";
            const DocumentType docType = DocumentType.WorkingPaper;

            string docNumber = docGenerator.GeneratePaperDocumentNumber(docOrder, group, us, meeting, title,docType,number,null);
            string expectedString = group.DocumentPrefix + "-" + us.Abbreviation + "-M" + meeting.Number + "-"+ DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType) + number + "-" + title;
            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        /// <summary>
        /// Test Generic Document Number Generation
        /// </summary>
        [TestMethod]
        public void GenerateGenericPaper_Test()
        {
            const int number = 1010;
            Group group = MakeGroup();
            List<string> docOrder = new List<string> {"Title","DocType", "Year","Number"};
            const DocumentType docType = DocumentType.Document;
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateGenericDocumentNumber(docOrder, group,docType, number);
            string expectedString = group.DocumentPrefix + DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType) + "(" + DateTime.UtcNow.Year+")"+number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateMinutesDocument_Test()
        {
            Group group = MakeGroup();
            const int number = 1010;
            List<string> docOrder = new List<string> { "Group","DocType", "Year","Number","Meeting" };
            const DocumentType docType = DocumentType.Agenda;
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateMinutesDocumentNumber(docOrder,group,docType,number,meeting);
            string expectedString = group.DocumentPrefix + DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType) + "(" + DateTime.UtcNow.Year + ")" + number+"-"+meeting.Number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateRoMDocument_Test()
        {
            Group group = MakeGroup();
            const int number = 2456;
            List<string> docOrder = new List<string>{"Group","DocType","Year","Number","Meeting","Corrigendum"};
            const DocumentType docType = DocumentType.Record;
            const int corrigendum = 22;
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateRoMDocumentNumber(docOrder, group,meeting, docType, number,null);
            string expectedString = group.DocumentPrefix + DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType) + "(" + DateTime.UtcNow.Year + ")" + number+"-"+meeting.Number;

            string docNumber2 = docGenerator.GenerateRoMDocumentNumber(docOrder, group,meeting, docType, number, corrigendum);
            string expectedString2 = group.DocumentPrefix + DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType) + "(" + DateTime.UtcNow.Year + ")" + number + "-" + meeting.Number + "-COR" + corrigendum;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
            Assert.AreEqual(docNumber2, expectedString2, "expected: " + expectedString2 + " returned: " + docNumber2);
        }

        [TestMethod]
        public void GenerateHandoutDocument_Test()
        {
            Group group = MakeGroup();
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            const int number = 11;
            List<string> docOrder = new List<string>{"DocType","Meeting","Number"};
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateHandoutDocumentNumber(docOrder, number, meeting);
            string expectedString = DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(DocumentType.HandOut) + "-" + meeting.Number + "-" + number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateAgendaDocument_Test()
        {
            Group group = MakeGroup();
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            const int number = 11;
            List<string> docOrder= new List<string>{"Group","DocType","Year","Number","Meeting","Revision"};
            const DocumentType doctType=DocumentType.Agenda;
            DocumentRevision revision = new DocumentRevision(new File());
            revision.RevisionNumber = 10;
            DocumentNumberGenerator docGenerator= new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateAgendaDocumentNumber(docOrder, group, doctType,number,meeting,revision);
            string expectedString = group.DocumentPrefix + DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(doctType) + "(" +DateTime.UtcNow.Year + ")" + number + "-" + meeting.Number + "-REV" + revision.RevisionNumber;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }
    }
}
