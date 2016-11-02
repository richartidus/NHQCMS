using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="RecordAction"/>s within a <see cref="Report"/>.
    /// </summary>
    public class RecordActionPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionPartialViewModel"/> class.
        /// </summary>
        /// <param name="recordAgendaItem">The parent item that the <see cref="RecordAction"/>s belong to.</param>
        public RecordActionPartialViewModel(RecordAgendaItem recordAgendaItem)
        {
            if (recordAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(recordAgendaItem));
            }

            RecordAgendaItemId = recordAgendaItem.Id;

            if (recordAgendaItem.ReportActions != null)
            {
                RecordActions = recordAgendaItem.ReportActions
                    .Select(recordAction => new RecordActionPartialItemViewModel(recordAction))
                    .OrderBy(agendaAction => agendaAction.Position);
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="RecordAgendaItem"/>.
        /// </summary>
        public int RecordAgendaItemId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="RecordActions"/> that belong to the
        /// <see cref="RecordAgendaItem"/>.
        /// </summary>
        public IEnumerable<RecordActionPartialItemViewModel> RecordActions { get; private set; }
    }
}