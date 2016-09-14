using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Tests for <see cref="RecordAction"/>.
    /// </summary>
    [TestClass]
    public class RecordActionTests
    {
        /// <summary>
        /// Ensures <see cref="RecordAction.Status"/> correctly sets valid values.
        /// </summary>
        [TestMethod]
        public void Status_Valid_Sets()
        {
            const DiscussionStatus validStatus = DiscussionStatus.Discussed;
            var recordAction = new RecordAction();

            recordAction.Status = validStatus;

            Assert.AreEqual(validStatus, recordAction.Status);
        }

        /// <summary>
        /// Ensures <see cref="RecordAction.Status"/> defaults to <see cref="DiscussionStatus.NotDiscussed"/> on newly
        /// created objects.
        /// </summary>
        [TestMethod]
        public void Status_New_NotDiscussed()
        {
            var recordAction = new RecordAction();

            Assert.AreEqual(DiscussionStatus.NotDiscussed, recordAction.Status);
        }

        /// <summary>
        /// Ensures <see cref="RecordAction.State"/> correctly sets valid values.
        /// </summary>
        [TestMethod]
        public void State_Valid_Sets()
        {
            const AgendaItemElementState validState = AgendaItemElementState.Closed;
            var recordAction = new RecordAction();

            recordAction.State = validState;

            Assert.AreEqual(validState, recordAction.State);
        }

        /// <summary>
        /// Ensures <see cref="RecordAction.State"/> defaults to <see cref="AgendaItemElementState.Open"/> on newly
        /// created objects.
        /// </summary>
        [TestMethod]
        public void State_New_Open()
        {
            var recordAction = new RecordAction();

            Assert.AreEqual(AgendaItemElementState.Open, recordAction.State);
        }
    }
}
