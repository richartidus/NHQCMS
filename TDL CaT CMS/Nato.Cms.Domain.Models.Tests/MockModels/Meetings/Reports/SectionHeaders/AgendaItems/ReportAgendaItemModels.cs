using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Sample <see cref="ReportAgendaItem"/> models for use in tests.
    /// </summary>
    public static class ReportAgendaItemModels
    {
        /// <summary>
        /// Gets a <see cref="ReportAgendaItem"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static ReportAgendaItem GetValidReportAgendaItem(int id = 1)
        {
            return new ReportAgendaItem(id)
            {
                Report_Section_Header = ReportSectionHeaderModels.GetValidReportSectionHeader(),
                ReportActions = new List<ReportAction>(),
                RecordActionItems = new List<RecordActionItem>()
            };
        }
    }
}
