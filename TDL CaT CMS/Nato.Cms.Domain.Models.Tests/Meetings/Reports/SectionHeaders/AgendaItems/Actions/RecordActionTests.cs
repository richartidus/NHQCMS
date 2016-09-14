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
    }
}
