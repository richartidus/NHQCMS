using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Unit tests for the <see cref="ReportAgendaItem"/> domain model.
    /// </summary>
    [TestClass]
    public class ReportAgendaItemTests
    {
        /// <summary>
        /// Ensures that when no <see cref="ReportAction"/>s or <see cref="RecordActionItem"/>s have been discussed,
        /// <see cref="ReportAgendaItem.AllDiscussed"/> return false.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_NoneDiscussed_False()
        {
            // Arrange.
            var reportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            reportAgendaItem.ReportActions.Add(new ReportAction());
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem());

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensures that when only some <see cref="ReportAction"/>s or <see cref="RecordActionItem"/>s have been discussed,
        /// <see cref="ReportAgendaItem.AllDiscussed"/> return false.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_SomeDiscussed_False()
        {
            // Arrange.
            var reportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            reportAgendaItem.ReportActions.Add(new ReportAction());
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem());
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem { Status = RecordActionItemStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensures that when all <see cref="ReportAction"/>s and <see cref="RecordActionItem"/>s have been discussed,
        /// <see cref="ReportAgendaItem.AllDiscussed"/> return true.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_AllDiscussed_True()
        {
            // Arrange.
            var reportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            reportAgendaItem.ReportActions.Add(new ReportAction { Status = "Discussed" });
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem { Status = RecordActionItemStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Ensures that when only <see cref="ReportAction"/>s have been discussed and no <see cref="RecordActionItem"/>,
        /// are available then <see cref="ReportAgendaItem.AllDiscussed"/> return true.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_OnlyHasReportActionsButAllDiscussed_True()
        {
            // Arrange.
            var reportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            reportAgendaItem.ReportActions.Add(new ReportAction { Status = "Discussed" });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Ensures that when only <see cref="RecordActionItem"/>s have been discussed and no <see cref="ReportAction"/>,
        /// are available then <see cref="ReportAgendaItem.AllDiscussed"/> return true.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_OnlyHasRecordActionItemsButAllDiscussed_True()
        {
            // Arrange.
            var reportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem { Status = RecordActionItemStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsTrue(actual);
        }
    }
}
