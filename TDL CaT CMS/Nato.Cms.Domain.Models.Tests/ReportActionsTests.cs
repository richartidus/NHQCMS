using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the <see cref="ReportAction"/> class.
    /// </summary>
    [TestClass]
    public class ReportActionsTests
    {
        /// <summary>
        /// Ensures <see cref="ReportAction.Discussed"/> returns true when <see cref="ReportAction.Status"/>
        /// is set to "Discussed".
        /// </summary>
        [TestMethod]
        public void Discussed_Discussed_True()
        {
            // Arrange.
            var reportAction = new ReportAction();

            // Act.
            reportAction.Status = "Discussed";
            var actual = reportAction.Discussed;

            // Assert.
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Ensures <see cref="ReportAction.Discussed"/> returns false when <see cref="ReportAction.Status"/>
        /// is set to "NotDiscussed".
        /// </summary>
        [TestMethod]
        public void Discussed_NotDiscussed_False()
        {
            // Arrange.
            var reportAction = new ReportAction();

            // Act.
            reportAction.Status = "NotDiscussed";
            var actual = reportAction.Discussed;

            // Assert.
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Ensures <see cref="ReportAction.Discussed"/> returns false when <see cref="ReportAction.Status"/>
        /// is set to "Revisited".
        /// </summary>
        [TestMethod]
        public void Discussed_ToBeRevisited_False()
        {
            // Arrange.
            var reportAction = new ReportAction();

            // Act.
            reportAction.Status = "Revisited";
            var actual = reportAction.Discussed;

            // Assert.
            Assert.IsFalse(actual);
        }
    }
}
