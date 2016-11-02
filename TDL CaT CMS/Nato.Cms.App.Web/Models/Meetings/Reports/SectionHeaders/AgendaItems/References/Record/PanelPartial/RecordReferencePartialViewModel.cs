using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="RecordReference"/>s within a <see cref="Report"/>.
    /// </summary>
    public class RecordReferencePartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferencePartialViewModel"/> class.
        /// </summary>
        /// <param name="recordAgendaItem">The parent item that the <see cref="RecordReference"/>s belong to.</param>
        public RecordReferencePartialViewModel(RecordAgendaItem recordAgendaItem)
        {
            if (recordAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(recordAgendaItem));
            }

            RecordAgendaItemId = recordAgendaItem.Id;

            if (recordAgendaItem.ReportReferences != null)
            {
                RecordReferences = recordAgendaItem.ReportReferences
                    .Select(recordReference => new RecordReferencePartialItemViewModel(recordReference))
                    .OrderBy(recordReference => recordReference.Position);
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="RecordAgendaItem"/>.
        /// </summary>
        public int RecordAgendaItemId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="RecordReferences"/> that belong to the
        /// <see cref="RecordAgendaItem"/>.
        /// </summary>
        public IEnumerable<RecordReferencePartialItemViewModel> RecordReferences { get; private set; }
    }
}