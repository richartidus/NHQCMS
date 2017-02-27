using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Sample <see cref="AgendaActionItem"/> models for use in tests.
    /// </summary>
    public static class AgendaActionItemModels
    {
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
                AgendaAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem(),
                MeetingRaisedAt = MeetingModels.GetValidMeeting()
            };
        }
    }
}
