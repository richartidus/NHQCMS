using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="ActionItem"/> domain model.
    /// </summary>
    [TestClass]
    public class ActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="ActionItem.FormattedNumber"/> returns a correctly formatted string.
        /// </summary>
        [TestMethod]
        public void FormattedNumber_ValidObject_Formats()
        {
            var actionItem = ActionItemModels.GetValidActionItem();
            var expectedString = $"{actionItem.Report.Meeting.Number:D2}/{actionItem.Number:D2}";

            var formattedNumber = actionItem.FormattedNumber;

            Assert.AreEqual(expectedString, formattedNumber);
        }
    }
}
