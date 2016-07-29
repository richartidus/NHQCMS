using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Unit tests for the <see cref="RecordActionItemTests"/> domain model.
    /// </summary>
    [TestClass]
    public class RecordActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="BaseActionItem.FormattedNumber"/> returns a correctly formatted string.
        /// </summary>
        [TestMethod]
        public void FormattedNumber_ValidObject_Formats()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedString =
                $"{actionItem.ReportAgendaItem.Report_Section_Header.Report.Meeting.Number:D2}/{actionItem.Number:D2}";

            var formattedNumber = actionItem.FormattedNumber;

            Assert.AreEqual(expectedString, formattedNumber);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItem.ReportAgendaItem"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_Valid_Stores()
        {
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            var expectedAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();

            actionItem.ReportAgendaItem = expectedAgendaItem;

            Assert.AreEqual(expectedAgendaItem, actionItem.ReportAgendaItem);
        }
    }
}
