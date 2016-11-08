using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Sample <see cref="AgendaSectionHeader"/> models for use in tests.
    /// </summary>
    public static class AgendaSectionHeaderModels
    {
        /// <summary>
        /// Gets a <see cref="AgendaSectionHeader"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static AgendaSectionHeader GetValidAgendaSectionHeader(int id = 0)
        {
            return new AgendaSectionHeader(id)
            {
                Agenda = AgendaModels.GetValidAgenda()
            };
        }
    }
}
