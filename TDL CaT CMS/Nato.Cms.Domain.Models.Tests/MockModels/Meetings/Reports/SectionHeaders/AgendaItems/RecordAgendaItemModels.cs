using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Sample <see cref="RecordAgendaItem"/> models for use in tests.
    /// </summary>
    public static class RecordAgendaItemModels
    {
        /// <summary>
        /// Gets a <see cref="RecordAgendaItem"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static RecordAgendaItem GetValidRecordAgendaItem(int id = 1)
        {
            return new RecordAgendaItem(id)
            {
                RecordSectionHeader = RecordSectionHeaderModels.GetValidRecordSectionHeader()
            };
        }
    }
}
