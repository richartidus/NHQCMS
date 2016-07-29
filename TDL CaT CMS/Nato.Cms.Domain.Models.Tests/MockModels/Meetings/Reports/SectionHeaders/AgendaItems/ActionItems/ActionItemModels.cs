using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Sample <see cref="BaseActionItem"/> models for use in tests.
    /// </summary>
    public static class ActionItemModels
    {
        /// <summary>
        /// Gets a <see cref="RecordActionItem"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static RecordActionItem GetValidRecordActionItem(int id = 0)
        {
            return new RecordActionItem(id)
            {
                Number = 1,
                ReportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem()
            };
        }

        /// <summary>
        /// Gets a <see cref="AgendaActionItem"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static AgendaActionItem GetValidAgendaActionItem(int id = 0)
        {
            return new AgendaActionItem(id)
            {
                Number = 1,
                AgendaItem = AgendaItemModels.GetValidAgendaItem()
            };
        }
    }
}
