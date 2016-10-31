using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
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
        /// Gets or sets the database ID of the <see cref="ReportAgendaItem"/> to raise the item against.
        /// </summary>
        public int ReportAgendaItemId { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordAction"/> to raise the item against.
        /// </summary>
        [Required]
        [DisplayName("Action")]
        public int RecordActionId { get; set; }

        /// <summary>
        /// Gets or sets list of <see cref="RecordAction"/>s associated with the <see cref="ReportAgendaItem"/>.
        /// </summary>
        public SelectList AvailableRecordActions { get; set; }
    }
}
