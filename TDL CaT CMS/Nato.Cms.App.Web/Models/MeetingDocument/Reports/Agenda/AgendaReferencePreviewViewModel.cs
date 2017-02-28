using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Agenda
{
    /// <summary>
    /// View model for <see cref="AgendaReference"/>s shown in an <see cref="Agenda"/> preview.
    /// </summary>
    public class AgendaReferencePreviewViewModel : BaseReferencePreviewViewModel<AgendaReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaReferencePreviewViewModel"/> class.
        /// </summary>
        /// <param name="agendaReference"><see cref="AgendaReference"/> to represent.</param>
        public AgendaReferencePreviewViewModel(AgendaReference agendaReference)
            : base(agendaReference)
        {
        }
    }
}