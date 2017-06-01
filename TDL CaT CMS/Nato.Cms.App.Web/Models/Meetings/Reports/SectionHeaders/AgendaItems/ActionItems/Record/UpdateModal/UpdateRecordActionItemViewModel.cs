using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.UpdateModal
{
    /// <summary>
    /// View model for updating an existing <see cref="RecordActionItem"/>.
    /// </summary>
    public class UpdateRecordActionItemViewModel : BaseActionItemViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordActionItem"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the associated <see cref="RecordAction"/>'s description.
        /// </summary>
        [Display(Name = "Associated with Action")]
        public string RecordActionDescription { get; set; }

        /// <summary>
        /// Gets or sets the state of the <see cref="RecordActionItem"/>.
        /// </summary>
        [Required]
        [EnumDataType(typeof(AgendaItemElementState))]
        public AgendaItemElementState State { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="RecordAgendaItem"/> the action item is for.
        /// </summary>
        public int RecordAgendaItemId { get; set; }
    }
}
