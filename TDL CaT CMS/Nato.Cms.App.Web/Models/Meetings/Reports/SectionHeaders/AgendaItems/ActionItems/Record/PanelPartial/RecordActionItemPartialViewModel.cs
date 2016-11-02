using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="RecordActionItem"/> within a <see cref="Report"/>.
    /// </summary>
    public class RecordActionItemPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemPartialViewModel"/> class.
        /// </summary>
        /// <param name="reportAgendaItem">The parent item that the <see cref="RecordActionItem"/> belong to.</param>
        public RecordActionItemPartialViewModel(RecordAgendaItem reportAgendaItem)
        {
            if (reportAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(reportAgendaItem));
            }

            ReportAgendaItemId = reportAgendaItem.Id;

            if (reportAgendaItem.RecordActionItems != null)
            {
                RecordActionItems = reportAgendaItem.RecordActionItems
                    .Select(recordActionItem => new RecordActionItemPartialItemViewModel(recordActionItem));
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="RecordAgendaItem"/>.
        /// </summary>
        public int ReportAgendaItemId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="RecordActionItem"/> that belong to the
        /// <see cref="RecordAgendaItem"/>.
        /// </summary>
        public IEnumerable<RecordActionItemPartialItemViewModel> RecordActionItems { get; private set; }
    }
}