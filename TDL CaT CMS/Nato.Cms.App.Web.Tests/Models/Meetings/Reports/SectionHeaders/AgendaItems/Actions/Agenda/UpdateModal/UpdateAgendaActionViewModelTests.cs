using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.UpdateModal;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.UpdateModal
{
    /// <summary>
    /// Tests for <see cref="UpdateAgendaActionViewModel"/>.
    /// </summary>
    [TestClass]
    public class UpdateAgendaActionViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="UpdateAgendaActionViewModel"/> sets
        /// <see cref="UpdateAgendaActionViewModel.Id"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsId()
        {
            var agendaAction = AgendaActionModels.GetValidAgendaAction(1);

            var viewModel = new UpdateAgendaActionViewModel(agendaAction);

            Assert.AreEqual(agendaAction.Id, viewModel.Id);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="UpdateAgendaActionViewModel"/> sets
        /// <see cref="UpdateAgendaActionViewModel.Description"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsDescription()
        {
            var agendaAction = AgendaActionModels.GetValidAgendaAction();

            var viewModel = new UpdateAgendaActionViewModel(agendaAction);

            Assert.AreEqual(agendaAction.Description, viewModel.Description);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="UpdateAgendaActionViewModel"/> throws if a null
        /// <see cref="AgendaAction"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_Null_Throws()
        {
            try
            {
                new UpdateAgendaActionViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("agendaAction", exception.ParamName);
            }
        }
    }
}
