using System;
using System.Collections.Generic;
using System.Globalization;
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
        /// Generate the Document Number/Name for a Change Proposals with all the information retrieved from the UI and the user's Account Id
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="docRelevancy"></param>
        /// <param name="item"></param>
        /// <param name="nation"></param>
        /// <param name="meeting"></param>
        /// <param name="number"></param>
        /// <param name="revision"></param>
        /// <returns>completed string for the document number/name</returns>
        public static string GenerateChangeProposalDocumentNumber(List<string> docComponentOrder, Group group, DocumentRelevancy docRelevancy, ConfigurationItem item,
            Nation nation, Meeting meeting, int number, int? revision)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group",group.DocumentPrefix},
                {"Nation",nation.Abbreviation},
                {"Meeting","M"+meeting.Number},
                {"Revision", revision!=null ? revision.ToString() : "1"},
                {"ConfigurationItem", item.Abbreviation},
                {"Relevancy",DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(docRelevancy)},
                {"Number",number.ToString(CultureInfo.InvariantCulture)}
            };

            return DocumentNumberGenerator.BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate Working/Information Paper or Presentation Document numbers
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="nation"></param>
        /// <param name="meeting"></param>
        /// <param name="title"></param>
        /// <param name="docType"></param>
        /// <param name="number"></param>
        /// <param name="revision"></param>
        /// <returns></returns>
        public static string GeneratePaperDocumentNumber(List<string> docComponentOrder, Group group, Nation nation,
            Meeting meeting, string title, DocumentType docType, int number, int? revision)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group", group.DocumentPrefix},
                {"Nation", nation.Abbreviation},
                {"Meeting", "M" + meeting.Number},
                {"Revision", revision != null ? revision.ToString() : "1"},
                {"DocType",docType.Abbreviation},
                {"Number", number.ToString(CultureInfo.InvariantCulture)},
                {"Title",title}
            };

            return DocumentNumberGenerator.BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate Generic Documents and Notices
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="docType"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public static string GenerateGenericDocumentNumber(List<string> docComponentOrder, Group group, DocumentType docType, int number)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Title",group.DocumentPrefix},
                {"DocType",docType.Abbreviation},
                {"Year","("+DateTime.UtcNow.Year+")"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)}
            };

            return DocumentNumberGenerator.BuildDocNumberString(docComponentOrder, components);
        }

        public static string GenerateHandoutDocumentNumber(List<string> docComponentOrder, int number, Meeting meeting)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"DocType","H"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
                {"Meeting",meeting.Number.ToString(CultureInfo.InvariantCulture)}
            };

            return DocumentNumberGenerator.BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate the doc number in the Minutes format
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="docType"></param>
        /// <param name="number"></param>
        /// <param name="meeting"></param>
        /// <returns></returns>
        public static string GenerateMinutesDocumentNumber(List<string> docComponentOrder, Group group, DocumentType docType, int number, Meeting meeting)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group",group.DocumentPrefix},
                {"DocType",docType.Abbreviation},
                {"Year","("+DateTime.UtcNow.Year+")"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
                {"Meeting","-"+meeting.Number}
            };

            return DocumentNumberGenerator.BuildDocNumberString(docComponentOrder, components);
        }

        public static string GenerateAgendaDocumentNumber(List<string> docComponentOrder, Group group, DocumentType docType,
            int number, Meeting meeting, int revision)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group",group.DocumentPrefix},
                {"DocType",docType.Abbreviation},
                {"Year","("+DateTime.UtcNow.Year+")"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
                {"Meeting","-"+meeting.Number},
                {"Revision","-REV"+revision}
            };

            return DocumentNumberGenerator.BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate the doc number in the RoM format
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="meeting"></param>
        /// <param name="docType"></param>
        /// <param name="number"></param>
        /// <param name="corrigendum"></param>
        /// <returns></returns>
        public static string GenerateRoMDocumentNumber(List<string> docComponentOrder, Group group, Meeting meeting, DocumentType docType, int number, int? corrigendum)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group",group.DocumentPrefix},
                {"DocType",docType.Abbreviation},
                {"Year","("+DateTime.UtcNow.Year+")"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
                {"Meeting","-"+meeting.Number},
                {"Corrigendum",corrigendum!=null ? "-COR"+corrigendum:null}
            };

            return DocumentNumberGenerator.BuildDocNumberString(docComponentOrder, components);
        }

        public static string GenerateAcThreeTwoTwoDocumentNumber(List<string> docOrder, string docKind, Group group, DocumentType docType, int number)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Kind",docKind},
                {"Group",group.DocumentPrefix},
                {"DocType",docType.Abbreviation},
                {"Year",DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture)},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
            };

            return DocumentNumberGenerator.BuildDocNumberString(docOrder, components);
        }

        public static string GenerateCommentSheetNumber(List<string> docOrder, string docNumber, Nation nation, Meeting meeting)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"DocNumber",docNumber},
                {"Nation",nation.Abbreviation},
                {"DocType","C"},
                {"Meeting",meeting.Number.ToString(CultureInfo.InvariantCulture)}
            };

            return DocumentNumberGenerator.BuildDocNumberString(docOrder, components);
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


            string docNumber = GenerateChangeProposalDocumentNumber(docOrder, group, docRelevancy, item, us, meeting, Number, null);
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
            
            const string title = "Testing";
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper","Working Paper","WP",1,1);

            string docNumber = GeneratePaperDocumentNumber(docOrder, group, us, meeting, title, docType, Number, null);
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
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP",1,1);


            string docNumber = GenerateGenericDocumentNumber(docOrder, group, docType, Number);
            string expectedString = group.DocumentPrefix + docType.Abbreviation + "(" + DateTime.UtcNow.Year+")"+Number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateMinutesDocument_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string> { "Group","DocType", "Year","Number","Meeting" };
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP",1,1);
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            

            string docNumber = GenerateMinutesDocumentNumber(docOrder,group,docType,Number,meeting);
            string expectedString = group.DocumentPrefix + docType.Abbreviation + "(" + DateTime.UtcNow.Year + ")" + Number+"-"+meeting.Number;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateRoMDocument_Test()
        {
            Group group = MakeGroup();
            List<string> docOrder = new List<string>{"Group","DocType","Year","Number","Meeting","Corrigendum"};
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP",1,1);
            const int corrigendum = 22;
            Meeting meeting = new Meeting(1, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5), group, 1);
            

            string docNumber = GenerateRoMDocumentNumber(docOrder, group,meeting, docType, Number,null);
            string expectedString = group.DocumentPrefix + docType.Abbreviation + "(" + DateTime.UtcNow.Year + ")" + Number+"-"+meeting.Number;

            string docNumber2 = GenerateRoMDocumentNumber(docOrder, group,meeting, docType, Number, corrigendum);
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
            

            string docNumber = GenerateHandoutDocumentNumber(docOrder, Number, meeting);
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
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP",1,1);
            DocumentFile docFile = new DocumentFile(meeting.Id, 1, 1, 1, 1, 1, 1, 1,1) { RevisionNumber = 10 };
            
            string docNumber = GenerateAgendaDocumentNumber(docOrder, group, docType,Number,meeting,docFile.RevisionNumber);
            string expectedString = group.DocumentPrefix + docType.Abbreviation + "(" +DateTime.UtcNow.Year + ")" + Number + "-" + meeting.Number + "-REV" + docFile.RevisionNumber;

            Assert.AreEqual(docNumber, expectedString, "expected: " + expectedString + " returned: " + docNumber);
        }

        [TestMethod]
        public void GenerateACThreeTwoTwoDcument_Test()
        {
            Group group = MakeGroup();
            List<string> tagList = new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" };
            DocumentType docType = new DocumentType(tagList, "WorkingPaper", "Working Paper", "WP",1,1);
            List<string> docOrder = new List<string>{"Kind","(","Group",")","DocType","(","Year",")","Number"};
            

            string docNumber = GenerateAcThreeTwoTwoDocumentNumber(docOrder, "AC/322", group, docType, Number);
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
            
            string docNumber = GenerateChangeProposalDocumentNumber(docOrder, group, docRelevancy, item, us, meeting, Number, null);

            Nation gbp = new Nation("Great Britain"){Abbreviation = "GBR",ShortAbbreviation = "GB"};
            List<string> commDocOrder = new List<string>{"DocNumber","-","Nation","-","DocType","-","Meeting"};
            string commentNumber = GenerateCommentSheetNumber(commDocOrder,docNumber, gbp, meeting);
            string expectedCommentNumber = docNumber + "-" + gbp.Abbreviation + "-" + "C" + "-" + meeting.Number;

            Assert.AreEqual(commentNumber, expectedCommentNumber, "expected: " + expectedCommentNumber + " returned: " + commentNumber);
        }
    }
}
