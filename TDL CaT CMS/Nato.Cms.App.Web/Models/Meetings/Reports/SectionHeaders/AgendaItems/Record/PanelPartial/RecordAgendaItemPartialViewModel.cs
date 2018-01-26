using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="RecordAgendaItem"/>s within an
    /// <see cref="RecordSectionHeader"/>.
    /// </summary>
    public class RecordAgendaItemPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAgendaItemPartialViewModel"/> class.
        /// </summary>
        /// <param name="recordSectionHeader">
        /// The parent item that the <see cref="RecordAgendaItem"/>s belong to.
        /// </param>
        public RecordAgendaItemPartialViewModel(RecordSectionHeader recordSectionHeader)
        {
            if (recordSectionHeader == null)
            {
                throw new ArgumentNullException(nameof(recordSectionHeader));
            }

            RecordSectionHeaderId = recordSectionHeader.Id;
            RecordSectionHeaderPosition = recordSectionHeader.Position;

            if (recordSectionHeader.RecordAgendaItems != null)
            {
                RecordAgendaItems = recordSectionHeader.RecordAgendaItems
                    .Select(recordAgendaItem => new RecordAgendaItemPartialItemViewModel(recordAgendaItem))
                    .OrderBy(recordAgendaItem => recordAgendaItem.Position);
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="RecordSectionHeader"/>.
        /// </summary>
        public int RecordSectionHeaderId { get; private set; }

        /// <summary>
        /// Gets the agenda item's section position of the parent <see cref="RecordSectionHeader"/>.
        /// </summary>
        public int RecordSectionHeaderPosition { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="RecordAgendaItems"/> that belong to the
        /// <see cref="RecordSectionHeader"/>.
        /// </summary>
        public IEnumerable<RecordAgendaItemPartialItemViewModel> RecordAgendaItems { get; private set; }
    }
}
