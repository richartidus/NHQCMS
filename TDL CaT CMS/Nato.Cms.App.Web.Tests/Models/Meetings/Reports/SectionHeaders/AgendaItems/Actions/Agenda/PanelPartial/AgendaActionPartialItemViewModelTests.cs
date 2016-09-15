using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.PanelPartial;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.PanelPartial
{
    /// <summary>
    /// Tests for <see cref="AgendaActionPartialItemViewModel"/>.
    /// </summary>
    [TestClass]
    public class AgendaActionPartialItemViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialItemViewModel"/> throws if a null
        /// <see cref="AgendaAction"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullAgendaAction_Throws()
        {
            try
            {
                new AgendaActionPartialItemViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("agendaAction", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialItemViewModel"/> correctly sets the
        /// <see cref="AgendaActionPartialItemViewModel.Id"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsId()
        {
            const int expectedId = 99999;
            var validAgendaAction = AgendaActionModels.GetValidAgendaAction(expectedId);

            var viewModel = new AgendaActionPartialItemViewModel(validAgendaAction);

            Assert.AreEqual(expectedId, viewModel.Id);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialItemViewModel"/> correctly sets the
        /// <see cref="AgendaActionPartialItemViewModel.Position"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsPosition()
        {
            var validAgendaItem = AgendaActionModels.GetValidAgendaAction();
            var expectedPosition = validAgendaItem.Position;

            var viewModel = new AgendaActionPartialItemViewModel(validAgendaItem);

            Assert.AreEqual(expectedPosition, viewModel.Position);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialItemViewModel"/> correctly sets the
        /// <see cref="AgendaActionPartialItemViewModel.Description"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsDescription()
        {
            var validAgendaItem = AgendaActionModels.GetValidAgendaAction();
            var expectedDescription = validAgendaItem.Description;

            var viewModel = new AgendaActionPartialItemViewModel(validAgendaItem);

            Assert.AreEqual(expectedDescription, viewModel.Description);
        }
    }
}
