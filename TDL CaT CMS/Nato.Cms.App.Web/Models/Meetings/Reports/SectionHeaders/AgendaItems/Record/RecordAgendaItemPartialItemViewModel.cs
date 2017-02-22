using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record
{
    /// <summary>
    /// View model for an individual <see cref="RecordAgendaItem"/> within a panel partial.
    /// </summary>
    public class RecordAgendaItemPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAgendaItemPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="recordAgendaItem">Item the view model will represent.</param>
        public RecordAgendaItemPartialItemViewModel(RecordAgendaItem recordAgendaItem)
        {
            if (recordAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(recordAgendaItem));
            }

            Id = recordAgendaItem.Id;
            Position = recordAgendaItem.Position;
            Name = recordAgendaItem.Name;
        }

        /// <summary>
        /// Gets the database ID of the item.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the item with the parent section header.
        /// </summary>
        public int Position { get; private set; }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        public string Name { get; private set; }
    }
}
