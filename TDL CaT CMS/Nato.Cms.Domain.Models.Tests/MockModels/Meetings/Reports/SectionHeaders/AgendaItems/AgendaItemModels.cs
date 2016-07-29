namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Sample <see cref="AgendaItem"/> models for use in tests.
    /// </summary>
    public static class AgendaItemModels
    {
        /// <summary>
        /// Gets a <see cref="AgendaItem"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static AgendaItem GetValidAgendaItem(int id = 0)
        {
            return new AgendaItem(id)
            {
                Section_Header = SectionHeaderModels.GetValidSectionHeader()
            };
        }
    }
}
