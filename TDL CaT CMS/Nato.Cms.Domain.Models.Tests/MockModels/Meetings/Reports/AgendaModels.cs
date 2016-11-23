using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports
{
    /// <summary>
    /// Sample <see cref="Agenda"/> models for use in tests.
    /// </summary>
    public static class AgendaModels
    {
        /// <summary>
        /// Gets an <see cref="Agenda"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static Agenda GetValidAgenda(int id = 0)
        {
            return new Agenda(id)
            {
                Meeting = MeetingModels.GetValidMeeting()
            };
        }
    }
}
