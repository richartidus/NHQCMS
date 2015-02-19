using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests the Report Model CRUD methods and any validation logic.
    /// </summary>
    [TestClass]
    public class Report_Tests
    {
        /// <summary>
        /// Ensure that the return type is as expected.
        /// </summary>
        [TestMethod]
        public void Report_Returns_List_Of_Report_Section_Headers_Type_Check()
        {
            var report = new Report(123);
            var reportSectionHeader = new List<ReportSectionHeader>
            {
                new ReportSectionHeader{ ReportId = 123}
            };
            report.ReportSectionHeader = reportSectionHeader;

            var result = report.GetSectionHeadersBasedOnReport(report.Id);

            Assert.IsInstanceOfType(result, typeof(IEnumerable<ReportSectionHeader>));
        }

        /// <summary>
        /// Check that the GetSectionHeadersBasedOnReport method is actually looking for the 
        /// correct ReportId and returns the ReportSectionHeader with ReportIds that match.
        /// </summary>
        [TestMethod]
        public void Report_Returns_List_Of_Report_Section_Headers_Correct_Value()
        {
            var report = new Report(123);
            var reportSectionHeader = new List<ReportSectionHeader>
            {
                new ReportSectionHeader{ ReportId = 456},
                new ReportSectionHeader{ ReportId = 123}, // Should return this one only in the list.
                new ReportSectionHeader{ ReportId = 789}
            };
            report.ReportSectionHeader = reportSectionHeader;

            var result = report.GetSectionHeadersBasedOnReport(report.Id).First();

            Assert.AreEqual(result.ReportId, 123);
        }
    }
}
