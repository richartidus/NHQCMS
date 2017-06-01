using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.UpdateModal
{
    /// <summary>
    /// View model for updating an <see cref="AgendaAgendaItem"/>.
    /// </summary>
    public class UpdateAgendaAgendaItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaAgendaItemViewModel"/> class.
        /// </summary>
        /// <param name="agendaAgendaItem">Item being updated.</param>
        public UpdateAgendaAgendaItemViewModel(AgendaAgendaItem agendaAgendaItem)
        {
            if (agendaAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(agendaAgendaItem));
            }

            Id = agendaAgendaItem.Id;
            Name = agendaAgendaItem.Name;
            AgendaSectionHeaderId = agendaAgendaItem.AgendaSectionHeader.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaAgendaItemViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UpdateAgendaAgendaItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaAgendaItem"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name for the item.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets the ID of the <see cref="AgendaSectionHeader"/> the item belongs to.
        /// </summary>
        public int AgendaSectionHeaderId { get; }
    }
}
