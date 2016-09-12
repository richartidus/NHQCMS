using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Unit tests for the <see cref="AgendaActionItemTests"/> domain model.
    /// </summary>
    [TestClass]
    public class AgendaActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="BaseActionItem.FormattedNumber"/> returns a correctly formatted string.
        /// </summary>
        [TestMethod]
        public void FormattedNumber_ValidObject_Formats()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();
            var expectedString =
                $"{actionItem.AgendaItem.Section_Header.Meeting.Number:D2}/{actionItem.Number:D2}";

            var formattedNumber = actionItem.FormattedNumber;

            Assert.AreEqual(expectedString, formattedNumber);
        }

        /// <summary>
        /// Ensures that <see cref="AgendaActionItem.AgendaItem"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void AgendaItem_Valid_Stores()
        {
            var actionItem = AgendaActionItemModels.GetValidAgendaActionItem();
            var expectedAgendaItem = AgendaItemModels.GetValidAgendaItem();

            actionItem.AgendaItem = expectedAgendaItem;

            Assert.AreEqual(expectedAgendaItem, actionItem.AgendaItem);
        }
    }
}
