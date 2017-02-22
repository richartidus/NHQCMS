using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.NewModal
{
    /// <summary>
    /// View model for creating new <see cref="AgendaAgendaItem"/>.
    /// </summary>
    public class NewAgendaAgendaItemViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="AgendaSectionHeader"/> that the item will be raised against.
        /// </summary>
        [Required]
        public int AgendaSectionHeaderId { get; set; }

        /// <summary>
        /// Gets or sets the name of the new item.
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}
