using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Unit tests for the <see cref="ReportAgendaItem"/> domain model.
    /// </summary>
    [TestClass]
    public class ReportAgendaItemTests
    {
        /// <summary>
        /// Ensures <see cref="ReportAgendaItem.GetNextRecordActionItemNumber"/> returns 1 if there are no existing
        /// items in <see cref="ReportAgendaItem.RecordActionItems"/>.
        /// </summary>
        [TestMethod]
        public void GetNextRecordActionItemNumber_NoExistingItems_One()
        {
            const int expectedNextActionItemNumber = 1;

            var reportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            reportAgendaItem.RecordActionItems = new List<RecordActionItem>();

            var nextActionItemNumber = reportAgendaItem.GetNextRecordActionItemNumber();

            Assert.AreEqual(expectedNextActionItemNumber, nextActionItemNumber);
        }

        /// <summary>
        /// Ensures <see cref="ReportAgendaItem.GetNextRecordActionItemNumber"/> returns the next number if there are
        /// existing items in <see cref="ReportAgendaItem.RecordActionItems"/>.
        /// </summary>
        [TestMethod]
        public void GetNextRecordActionItemNumber_ExistingItems_NextNumber()
        {
            var reportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            reportAgendaItem.RecordActionItems = new List<RecordActionItem>();

            // Loop over multiple action items to ensure that the next number is always returned.
            for (var actionItemCount = 1; actionItemCount < 10; actionItemCount++)
            {
                var highestRecordActionItem = RecordActionItemModels.GetValidRecordActionItem();
                highestRecordActionItem.Number = actionItemCount;
                reportAgendaItem.RecordActionItems.Add(highestRecordActionItem);

                var expectedNextActionItemNumber = actionItemCount + 1;
                var nextActionItemNumber = reportAgendaItem.GetNextRecordActionItemNumber();
                Assert.AreEqual(expectedNextActionItemNumber, nextActionItemNumber);
            }
        }
    }
}
