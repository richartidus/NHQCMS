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

        private static Group MakeCThreeGroup()
        {
            Group grp = new Group("C3B") {DocumentPrefix = "AC/322"};

            return grp;
        }

        private static Group MakeCapOneGroup()
        {
            Group grp = new Group("CaP1"){DocumentPrefix = "AC/322(CP1)"};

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
        /// Test Generic Document Number Generation (IMSM/IMSWM/MCM/IMSTAM)
        /// </summary>
        [TestMethod]
        public void GenerateGenericPaper_Test()
        {
            const int number = 1010;
            Group group = MakeGroup();
            List<string> docOrder = new List<string> {"Title", "Year"};
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateGenericDocumentNumber(docOrder, group, number);
            string expectedString = group.DocumentPrefix + number + "-" + DateTime.UtcNow.Year;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateCThreeBoardDocument_Test()
        {
            Group group = MakeCThreeGroup();
            const int number = 1010;
            List<string> docOrder = new List<string> { "Group","DocType", "Year","Number" };
            const DocumentType docType = DocumentType.Agenda;
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateCThreeBoardDocumentNumber(docOrder,group,"NATO",docType,number);
            string expectedString = group.DocumentPrefix + "-" + DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType) + "(" + DateTime.UtcNow.Year + ")" + number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateCaPOneDocument_Test()
        {
            Group group = MakeCapOneGroup();
            const int number = 2456;
            List<string> docOrder = new List<string>{"Group","DocType","Year","Number"};
            const DocumentType docType = DocumentType.Document;
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateCaPOneDocumentNumber(docOrder, group, docType, number);
            string expectedString = group.DocumentPrefix + DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType) + "(" + DateTime.UtcNow.Year + ")" + number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }
    }
}
