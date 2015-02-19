using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests the Report Section Header CRUD methods and any validation logic.
    /// </summary>
    [TestClass]
    public class ReportSectionHeader_Tests
    {
        /// <summary>
        /// Ensures that the return type is as expected.
        /// </summary>
        [TestMethod]
        public void ReportSectionHeader_Returns_List_Of_ReportAgendaItems_for_Section_Header_Id()
        {
            var reportSectionHeader = new ReportSectionHeader(123);
            var reportAgendaItems = new List<ReportAgendaItem>
            {
                new ReportAgendaItem { ReportSectionHeaderId = 123 }
            };
            reportSectionHeader.ReportAgendaItems = reportAgendaItems;

            var result = reportSectionHeader.GetReportAgendaItemBasedOnReportSectionHeader(reportSectionHeader.Id);

            Assert.IsInstanceOfType(result, typeof(IEnumerable<ReportAgendaItem>));
        }

        /// <summary>
        /// Ensures that the GetReportAgendaItemBasedOnReportSectionHeader method is actually looking for the
        /// correct ReportId and returns the ReportAgendaItem with the ReportSectionHeaderId that matches.
        /// </summary>
        [TestMethod]
        public void ReportSectionHeader_Returns_List_Of_ReportAgendaItems_Correct_Value()
        {
            var reportSectionHeader = new ReportSectionHeader(123);
            var reportAgendaItems = new List<ReportAgendaItem>
            {
                new ReportAgendaItem { ReportSectionHeaderId = 456 },
                new ReportAgendaItem { ReportSectionHeaderId = 123 },
                new ReportAgendaItem { ReportSectionHeaderId = 789 }
            };
            reportSectionHeader.ReportAgendaItems = reportAgendaItems;

            var result = reportSectionHeader.GetReportAgendaItemBasedOnReportSectionHeader(reportSectionHeader.Id).First();

            Assert.AreEqual(123, result.ReportSectionHeaderId);
        }

        /// <summary>
        /// If no results were found, an ArgumentException should be thrown indicating such result.
        /// </summary>
        [TestMethod]
        public void ReportSectionHeader_Throws_ArgumentException_On_No_Results_Found()
        {
            var reportSectionHeader = new ReportSectionHeader(); // Pass nothing in because we don't want to find a match.
            var reportAgendaItems = new List<ReportAgendaItem>
            {
                new ReportAgendaItem { ReportSectionHeaderId = 123 }
            };
            // Populate the ReportAgendaItems to prevent null from throwing an ArgumentException.
            reportSectionHeader.ReportAgendaItems = reportAgendaItems;

            try
            {
                reportSectionHeader.GetReportAgendaItemBasedOnReportSectionHeader(reportSectionHeader.Id);
                Assert.Fail("No Argument Exception was thrown when the Report Agenda Item return a count of 0");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// If the Enumeration from GetReportAgendaItemBasedOnReportSectionHeader yields no results, then 
        /// an ArgumentException is thrown with a matching message. This test checks that the message exists by
        /// causing this exception to be thrown.
        /// </summary>
        [TestMethod]
        public void ReportSectionHeader_ArgumentException_On_Get_ReportAgendaItem_Message_Is_As_Expected()
        {
            var reportSectionHeader = new ReportSectionHeader()
            {
                ReportAgendaItems = new List<ReportAgendaItem>()
            };
            var actual = default(string);
            var expected = "No Report Agenda Items Found For Id 123";

            try
            {
                reportSectionHeader.GetReportAgendaItemBasedOnReportSectionHeader(123);
            }
            catch (ArgumentException ex)
            {
                actual = ex.Message;
            }

            Assert.AreEqual(expected, actual);
        }
    }
}
