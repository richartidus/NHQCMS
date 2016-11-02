using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Sample <see cref="RecordAgendaItem"/> models for use in tests.
    /// </summary>
    public static class ReportAgendaItemModels
    {
        /// <summary>
        /// Gets a <see cref="RecordAgendaItem"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static RecordAgendaItem GetValidReportAgendaItem(int id = 1)
        {
            return new RecordAgendaItem(id)
            {
                Report_Section_Header = ReportSectionHeaderModels.GetValidReportSectionHeader(),
                ReportActions = new List<RecordAction>(),
                RecordActionItems = new List<RecordActionItem>()
            };
        }
    }
}
