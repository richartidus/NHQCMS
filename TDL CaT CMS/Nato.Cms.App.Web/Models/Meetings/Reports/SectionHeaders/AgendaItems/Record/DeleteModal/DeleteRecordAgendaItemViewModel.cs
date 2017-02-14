using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.DeleteModal
{
    /// <summary>
    /// View model for deleting an <see cref="RecordAgendaItem"/>.
    /// </summary>
    public class DeleteRecordAgendaItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteRecordAgendaItemViewModel"/> class.
        /// </summary>
        /// <param name="recordAgendaItem">Item the user is attempting to delete.</param>
        public DeleteRecordAgendaItemViewModel(RecordAgendaItem recordAgendaItem)
        {
            if (recordAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(recordAgendaItem));
            }

            Id = recordAgendaItem.Id;
            Name = recordAgendaItem.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteRecordAgendaItemViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteRecordAgendaItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordAgendaItem"/> being deleted.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        public string Name { get; private set; }
    }
}
