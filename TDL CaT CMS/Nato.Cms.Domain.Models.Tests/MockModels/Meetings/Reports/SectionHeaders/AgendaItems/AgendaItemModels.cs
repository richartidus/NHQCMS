using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Sample <see cref="AgendaAgendaItem"/> models for use in tests.
    /// </summary>
    public static class AgendaItemModels
    {
        /// <summary>
        /// Gets a <see cref="AgendaAgendaItem"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static AgendaAgendaItem GetValidAgendaItem(int id = 0)
        {
            return new AgendaAgendaItem(id)
            {
                AgendaSectionHeader = SectionHeaderModels.GetValidSectionHeader()
            };
        }
    }
}
