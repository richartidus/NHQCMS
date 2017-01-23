using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal
{
    /// <summary>
    /// View model for creating a new <see cref="RecordActionItem"/>.
    /// </summary>
    public class NewRecordActionItemViewModel : BaseActionItemViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordAgendaItem"/> to raise the item against.
        /// </summary>
        public int RecordAgendaItemId { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordAction"/> to raise the item against.
        /// </summary>
        [Required]
        [DisplayName("Associate with Action")]
        public int RecordActionId { get; set; }

        /// <summary>
        /// Gets or sets list of <see cref="RecordAction"/>s associated with the <see cref="RecordAgendaItem"/>.
        /// </summary>
        public SelectList AvailableRecordActions { get; set; }

        /// <summary>
        /// Gets or sets the next action item number to be created.
        /// </summary>
        [DisplayName("Next Action Item Number")]
        public string NextActionItemNumber { get; set; }
    }
}
