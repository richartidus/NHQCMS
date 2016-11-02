using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the Report Section Header Model.
    /// </summary>
    [TestClass]
    public class ReportSectionHeader_Tests
    {
        /// <summary>
        /// Test to ensure that the White Space at the beginning and end of a model is removed.
        /// </summary>
        [TestMethod]
        public void Report_Section_Header_Name_Is_Trimmed()
        {
            var reportSectionHeader = new RecordSectionHeader
            {
                Name = "   Example Name   "
            };

            Assert.AreEqual("Example Name", reportSectionHeader.Name);
        }
    }
}
