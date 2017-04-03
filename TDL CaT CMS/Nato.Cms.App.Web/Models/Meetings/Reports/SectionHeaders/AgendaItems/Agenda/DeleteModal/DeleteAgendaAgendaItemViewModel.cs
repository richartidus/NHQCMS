using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.DeleteModal
{
    /// <summary>
    /// View model for deleting an <see cref="AgendaAgendaItem"/>.
    /// </summary>
    public class DeleteAgendaAgendaItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaAgendaItemViewModel"/> class.
        /// </summary>
        /// <param name="agendaAgendaItem">Action the user is attempting to delete.</param>
        public DeleteAgendaAgendaItemViewModel(AgendaAgendaItem agendaAgendaItem)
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
        /// Initializes a new instance of the <see cref="DeleteAgendaAgendaItemViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteAgendaAgendaItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaAgendaItem"/> being deleted.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the ID of the <see cref="AgendaSectionHeader"/> the item belongs to.
        /// </summary>
        public int AgendaSectionHeaderId { get; }
    }
}
