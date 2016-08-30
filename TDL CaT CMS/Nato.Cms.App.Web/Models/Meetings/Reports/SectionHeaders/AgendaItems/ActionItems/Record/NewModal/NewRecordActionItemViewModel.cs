using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal
{
    /// <summary>
    /// View model for creating a new <see cref="RecordActionItem"/>.
    /// </summary>
    public class NewRecordActionItemViewModel : BaseRecordActionItemViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the <see cref="ReportAgendaItem"/> to raise the item against.
        /// </summary>
        public int ReportAgendaItemId { get; set; }
    }
}
