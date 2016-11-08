using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Unit tests for the <see cref="RecordAgendaItem"/> domain model.
    /// </summary>
    [TestClass]
    public class ReportAgendaItemTests
    {
        /// <summary>
        /// Ensures that when no <see cref="RecordAction"/>s or <see cref="RecordActionItem"/>s have been discussed,
        /// <see cref="RecordAgendaItem.AllDiscussed"/> return false.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_NoneDiscussed_False()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            reportAgendaItem.RecordActions.Add(new RecordAction());
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem());

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensures that when only some <see cref="RecordAction"/>s or <see cref="RecordActionItem"/>s have been discussed,
        /// <see cref="RecordAgendaItem.AllDiscussed"/> return false.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_SomeDiscussed_False()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            reportAgendaItem.RecordActions.Add(new RecordAction());
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem());
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem { Status = DiscussionStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensures that when all <see cref="RecordAction"/>s and <see cref="RecordActionItem"/>s have been discussed,
        /// <see cref="RecordAgendaItem.AllDiscussed"/> return true.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_AllDiscussed_True()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            reportAgendaItem.RecordActions.Add(new RecordAction { Status = DiscussionStatus.Discussed });
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem { Status = DiscussionStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Ensures that when only <see cref="RecordAction"/>s have been discussed and no <see cref="RecordActionItem"/>,
        /// are available then <see cref="RecordAgendaItem.AllDiscussed"/> return true.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_OnlyHasReportActionsButAllDiscussed_True()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            reportAgendaItem.RecordActions.Add(new RecordAction { Status = DiscussionStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Ensures that when only <see cref="RecordActionItem"/>s have been discussed and no <see cref="RecordAction"/>,
        /// are available then <see cref="RecordAgendaItem.AllDiscussed"/> return true.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_OnlyHasRecordActionItemsButAllDiscussed_True()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            reportAgendaItem.RecordActionItems.Add(new RecordActionItem { Status = DiscussionStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsTrue(actual);
        }
    }
}
