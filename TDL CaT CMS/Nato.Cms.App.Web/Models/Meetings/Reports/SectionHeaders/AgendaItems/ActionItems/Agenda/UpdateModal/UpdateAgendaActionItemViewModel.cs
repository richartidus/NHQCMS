using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.UpdateModal
{
    /// <summary>
    /// View model for updating an <see cref="AgendaActionItem"/>.
    /// </summary>
    public class UpdateAgendaActionItemViewModel : BaseActionItemViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaActionItem"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="AgendaAgendaItem"/> the action item belongs to.
        /// </summary>
        public int AgendaAgendaItemId { get; set; }
    }
}
