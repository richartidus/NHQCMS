using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Agenda
{
    /// <summary>
    /// View model for <see cref="AgendaActionItem"/>s shown in an <see cref="Agenda"/> preview.
    /// </summary>
    public class AgendaActionItemPreviewViewModel : BaseActionItemPreviewViewModel<AgendaActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionItemPreviewViewModel"/> class.
        /// </summary>
        /// <param name="agendaActionItem"><see cref="AgendaActionItem"/> to represent.</param>
        public AgendaActionItemPreviewViewModel(AgendaActionItem agendaActionItem)
            : base(agendaActionItem)
        {
        }
    }
}