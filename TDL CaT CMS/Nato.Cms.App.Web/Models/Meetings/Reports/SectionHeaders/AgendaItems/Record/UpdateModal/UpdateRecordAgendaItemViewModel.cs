using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.UpdateModal
{
    /// <summary>
    /// View model for updating an <see cref="RecordAgendaItem"/>.
    /// </summary>
    public class UpdateRecordAgendaItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordAgendaItemViewModel"/> class.
        /// </summary>
        /// <param name="recordAgendaItem">Item being updated.</param>
        public UpdateRecordAgendaItemViewModel(RecordAgendaItem recordAgendaItem)
        {
            if (recordAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(recordAgendaItem));
            }

            Id = recordAgendaItem.Id;
            Name = recordAgendaItem.Name;
            State = recordAgendaItem.State;
            RecordSectionHeaderId = recordAgendaItem.RecordSectionHeader.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordAgendaItemViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UpdateRecordAgendaItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordAgendaItem"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name for the item.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the state of the item.
        /// </summary>
        [Required]
        [EnumDataType(typeof(AgendaItemElementState))]
        public AgendaItemElementState State { get; set; }

        /// <summary>
        /// Gets the ID of the <see cref="RecordSectionHeader"/> the item belongs to.
        /// </summary>
        /// <remarks>Used to resolve parent header in views.</remarks>
        public int RecordSectionHeaderId { get; }
    }
}
