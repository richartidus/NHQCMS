using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Unit tests for the <see cref="RecordAgendaItem"/> domain model.
    /// </summary>
    [TestClass]
    public class RecordAgendaItemTests
    {
        /// <summary>
        /// Ensures that when no <see cref="RecordAction"/>s have been discussed,
        /// <see cref="RecordAgendaItem.AllDiscussed"/> return false.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_NoneDiscussed_False()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            reportAgendaItem.RecordActions.Add(new RecordAction());
            reportAgendaItem.RecordActions.Add(new RecordAction());

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensures that when only some <see cref="RecordAction"/>s have been discussed,
        /// <see cref="RecordAgendaItem.AllDiscussed"/> return false.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_SomeDiscussed_False()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            reportAgendaItem.RecordActions.Add(new RecordAction());
            reportAgendaItem.RecordActions.Add(new RecordAction { Status = DiscussionStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensures that when all <see cref="RecordAction"/>s have been discussed,
        /// <see cref="RecordAgendaItem.AllDiscussed"/> return true.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_AllDiscussed_True()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            reportAgendaItem.RecordActions.Add(new RecordAction { Status = DiscussionStatus.Discussed });
            reportAgendaItem.RecordActions.Add(new RecordAction { Status = DiscussionStatus.Discussed });

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Ensures that when no <see cref="RecordAction"/>s are available then <see cref="RecordAgendaItem.AllDiscussed"/>
        /// returns true.
        /// </summary>
        [TestMethod]
        public void AllDiscussed_NoRecordActions_True()
        {
            // Arrange.
            var reportAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();

            // Act.
            var actual = reportAgendaItem.AllDiscussed;

            // Assert.
            Assert.IsTrue(actual);
        }
    }
}
