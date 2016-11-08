using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Sample <see cref="AgendaAction"/> models for use in tests.
    /// </summary>
    public static class AgendaActionModels
    {
        /// <summary>
        /// Gets a <see cref="AgendaAction"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static AgendaAction GetValidAgendaAction(int id = 0)
        {
            return new AgendaAction(id)
            {
                Position = 1,
                Description = "Test Action",
                AgendaAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem()
            };
        }
    }
}
