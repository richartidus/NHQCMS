using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.NewModal;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.NewModal
{
    /// <summary>
    /// Tests for <see cref="NewAgendaActionViewModel"/>.
    /// </summary>
    [TestClass]
    public class NewAgendaActionViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="NewAgendaActionViewModel"/> throws if a null <see cref="AgendaItem"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullAgendaItem_Throws()
        {
            try
            {
                new NewAgendaActionViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("agendaItemRaisingAgainst", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="NewAgendaActionViewModel"/> sets the
        /// <see cref="NewAgendaActionViewModel.AgendaItemId"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsAgendaItemId()
        {
            const int expectedId = 99999;
            var agendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem(expectedId);

            var viewModel = new NewAgendaActionViewModel(agendaItem);

            Assert.AreEqual(expectedId, viewModel.AgendaItemId);
        }
    }
}
