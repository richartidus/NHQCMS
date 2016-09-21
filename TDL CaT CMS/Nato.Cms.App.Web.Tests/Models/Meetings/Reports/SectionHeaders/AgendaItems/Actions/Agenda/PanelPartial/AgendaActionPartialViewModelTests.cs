using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.PanelPartial;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.PanelPartial;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.PanelPartial
{
    /// <summary>
    /// Tests for <see cref="AgendaActionPartialViewModel"/>.
    /// </summary>
    [TestClass]
    public class AgendaActionPartialViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialViewModel"/> throws if a null
        /// <see cref="AgendaItem"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullAgendaAgendaItem_Throws()
        {
            try
            {
                new AgendaActionItemPartialViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("agendaAgendaItem", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialViewModel"/> correctly sets the
        /// <see cref="AgendaActionPartialViewModel.AgendaAgendaItemId"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsAgendaAgendaItemId()
        {
            const int expectedId = 99999;
            var validAgendaAgendaItem = AgendaItemModels.GetValidAgendaItem(expectedId);

            var viewModel = new AgendaActionPartialViewModel(validAgendaAgendaItem);

            Assert.AreEqual(expectedId, viewModel.AgendaAgendaItemId);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialViewModel"/> correctly sets the
        /// <see cref="AgendaActionPartialViewModel.AgendaActions"/> property to an empty list if there are no actions.
        /// </summary>
        [TestMethod]
        public void Constructor_NoAgendaActions_SetsEmptyList()
        {
            // Get an agenda agenda item and ensure it has no actions for the test.
            var validAgendaAgendaItem = AgendaItemModels.GetValidAgendaItem();
            validAgendaAgendaItem.MeetingActions = new List<AgendaAction>();

            // Build the view model.
            var viewModel = new AgendaActionPartialViewModel(validAgendaAgendaItem);

            // Assert the view model property has been set to an empty list (and is not null).
            Assert.IsNotNull(viewModel.AgendaActions);
            Assert.IsFalse(viewModel.AgendaActions.Any());
        }

        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialViewModel"/> correctly sets the
        /// <see cref="AgendaActionPartialViewModel.AgendaActions"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_WithAgendaActions_SetsAgendaActions()
        {
            const int expectedAgendaActionId = 99999;

            var agendaAgendaItemWithActions = AgendaItemModels.GetValidAgendaItem();
            agendaAgendaItemWithActions.MeetingActions = new List<AgendaAction>
            {
                AgendaActionModels.GetValidAgendaAction(expectedAgendaActionId)
            };

            var viewModel = new AgendaActionPartialViewModel(agendaAgendaItemWithActions);

            Assert.IsTrue(viewModel.AgendaActions.Any(agendaActionPartialItemViewModel =>
                agendaActionPartialItemViewModel.Id == expectedAgendaActionId));
        }

        /// <summary>
        /// Ensures the constructor of <see cref="AgendaActionPartialViewModel"/> correctly orders the
        /// <see cref="AgendaActionPartialViewModel.AgendaActions"/> property by position.
        /// </summary>
        [TestMethod]
        public void Constructor_WithAgendaActions_OrdersAgendaActions()
        {
            // Creates actions which not ordered by position.
            var actionA = AgendaActionModels.GetValidAgendaAction(1);
            actionA.Position = 2;
            var actionB = AgendaActionModels.GetValidAgendaAction(2);
            actionB.Position = 1;

            // Add the actions to the item, ensuring the order is still wrong.
            var agendaAgendaItemWithActions = AgendaItemModels.GetValidAgendaItem();
            agendaAgendaItemWithActions.MeetingActions = new List<AgendaAction> { actionA, actionB };

            // Create the view model.
            var viewModel = new AgendaActionPartialViewModel(agendaAgendaItemWithActions);

            // Ensure they are now organised by position.
            Assert.IsTrue(viewModel.AgendaActions.First().Position == 1);
            Assert.IsTrue(viewModel.AgendaActions.Last().Position == 2);
        }
    }
}
