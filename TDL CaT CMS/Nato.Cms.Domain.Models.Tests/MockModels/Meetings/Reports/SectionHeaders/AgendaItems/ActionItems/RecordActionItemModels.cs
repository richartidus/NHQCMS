using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Sample <see cref="RecordActionItem"/> models for use in tests.
    /// </summary>
    public static class RecordActionItemModels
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
                Deadline = DateTimeOffset.UtcNow.AddDays(7),
                Status = ActionItemStatus.Open,
                ReportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem(),
                MeetingRaisedAt = MeetingModels.GetValidMeeting(),
                Actionees = new List<ActionItemActionee>
                {
                    ActionItemActioneeModels.GetValidActionItemActioneeModel()
                }
            };
        }
    }
}
