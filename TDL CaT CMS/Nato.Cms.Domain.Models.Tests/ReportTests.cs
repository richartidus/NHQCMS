using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for <see cref="Report"/>.
    /// </summary>
    [TestClass]
    public class ReportTests
    {
        /// <summary>
        /// Ensures <see cref="Report.GetNextRecordActionItemNumber"/> returns 1 if there are no existing
        /// items in any of the <see cref="RecordActionItem"/> assigned to the record.
        /// </summary>
        [TestMethod]
        public void GetNextRecordActionItemNumber_NoExistingItems_One()
        {
            const int expectedNextActionItemNumber = 1;

            // Create an agenda item and ensure it has no action items.
            var recordAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            recordAgendaItem.RecordActionItems = new List<RecordActionItem>();

            // Create a section header and ensure it has only the agenda item above in it.
            var recordSectionHeader = ReportSectionHeaderModels.GetValidReportSectionHeader();
            recordSectionHeader.RecordAgendaItems = new [] { recordAgendaItem };

            // Create the report and assign the only section header to it.
            var report = ReportModels.GetValidReport();
            report.RecordSectionHeaders = new[] { recordSectionHeader };

            var nextActionItemNumber = report.GetNextRecordActionItemNumber(report.Meeting);

            Assert.AreEqual(expectedNextActionItemNumber, nextActionItemNumber);
        }

        /// <summary>
        /// Ensures <see cref="Report.GetNextRecordActionItemNumber"/> returns the next number if there are existing
        /// items in any of the <see cref="RecordActionItem"/> assigned to the record.
        /// </summary>
        [TestMethod]
        public void GetNextRecordActionItemNumber_ExistingItems_NextNumber()
        {
            // Create an agenda item and ensure it has no action items.
            var recordAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            recordAgendaItem.RecordActionItems = new List<RecordActionItem>();

            // Create a section header and ensure it has only the agenda item above in it.
            var recordSectionHeader = ReportSectionHeaderModels.GetValidReportSectionHeader();
            recordSectionHeader.RecordAgendaItems = new[] { recordAgendaItem };

            // Create the report and assign the only section header to it.
            var report = ReportModels.GetValidReport();
            report.RecordSectionHeaders = new[] { recordSectionHeader };

            // Loop over multiple action items to ensure that the next number is always returned.
            for (var actionItemCount = 1; actionItemCount < 10; actionItemCount++)
            {
                var highestRecordActionItem = RecordActionItemModels.GetValidRecordActionItem();
                highestRecordActionItem.Number = actionItemCount;
                recordAgendaItem.RecordActionItems.Add(highestRecordActionItem);

                var expectedNextActionItemNumber = actionItemCount + 1;
                var nextActionItemNumber = report.GetNextRecordActionItemNumber(report.Meeting);
                Assert.AreEqual(expectedNextActionItemNumber, nextActionItemNumber);
            }
        }
    }
}
