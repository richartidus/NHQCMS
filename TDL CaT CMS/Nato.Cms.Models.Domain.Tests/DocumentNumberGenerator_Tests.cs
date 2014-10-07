using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for <see cref="DocumentNumberGenerator"/> class
    /// </summary>
    [TestClass]
    class DocumentNumberGeneratorTests
    {
        private static Group MakeGroup()
        {
            return new Group("TDL");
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
            const DocumentType docType = DocumentType.ChangeProposal;
            const DocumentRelevancy docRelevancy = DocumentRelevancy.SingleDocument;
            const int number = 1;
            ConfigurationItem item = CreateConfigurationItem();
            Nation us = new Nation("United States") { Abbreviation = "USA", ShortAbbreviation = "US" };
            Meeting meeting = new Meeting(1,DateTime.UtcNow.Date,DateTime.UtcNow.Date.AddDays(5),group,1);
            DocumentNumberGenerator docGenerator = new DocumentNumberGenerator();

            string docNumber = docGenerator.GenerateNewDocumentNumber(docType, group, docRelevancy,item, us, meeting);
            string expectedString = group.Name + "-" + DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(docRelevancy) + "-" + number + "-" + item.Abbreviation + "-" +us.Abbreviation + "-M" + meeting.Number;

            Assert.AreEqual(docNumber,expectedString);
        }
    }
}
