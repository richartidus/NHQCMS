using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Sample <see cref="RecordAction"/> models for use in tests.
    /// </summary>
    public static class RecordActionModels
    {
        /// <summary>
        /// Gets a <see cref="RecordAction"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static RecordAction GetValidRecordAction(int id = 0)
        {
            return new RecordAction(id)
            {
                Position = 1,
                Description = "Test Action",
                RecordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem(),
                Comments = new List<RecordActionComment> { new RecordActionComment { Comment = "This is a test action with a meeting comment." } },
                Status = DiscussionStatus.NotDiscussed
            };
        }
    }
}
