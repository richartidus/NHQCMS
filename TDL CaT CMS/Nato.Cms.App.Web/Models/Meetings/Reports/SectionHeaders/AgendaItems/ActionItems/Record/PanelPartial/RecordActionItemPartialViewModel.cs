using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="RecordActionItem"/> within a <see cref="Record"/>.
    /// </summary>
    public class RecordActionItemPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemPartialViewModel"/> class.
        /// </summary>
        /// <param name="recordAgendaItem">The parent item that the <see cref="RecordActionItem"/> belong to.</param>
        public RecordActionItemPartialViewModel(RecordAgendaItem recordAgendaItem)
        {
            if (recordAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(recordAgendaItem));
            }

            RecordAgendaItemId = recordAgendaItem.Id;

            if (recordAgendaItem.RecordActionItems != null)
            {
                RecordActionItems = recordAgendaItem.RecordActionItems
                    .Select(recordActionItem => new RecordActionItemPartialItemViewModel(recordActionItem));
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="RecordAgendaItem"/>.
        /// </summary>
        public int RecordAgendaItemId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="RecordActionItem"/> that belong to the
        /// <see cref="RecordAgendaItem"/>.
        /// </summary>
        public IEnumerable<RecordActionItemPartialItemViewModel> RecordActionItems { get; private set; }
    }
}