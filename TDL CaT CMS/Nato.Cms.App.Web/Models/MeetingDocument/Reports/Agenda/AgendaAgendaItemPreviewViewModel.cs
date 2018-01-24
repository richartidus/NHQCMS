using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Agenda
{
    /// <summary>
    /// View model for <see cref="AgendaAgendaItem"/>s shown in an <see cref="Agenda"/> preview.
    /// </summary>
    public class AgendaAgendaItemPreviewViewModel : IAgendaItemPreviewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAgendaItemPreviewViewModel"/> class.
        /// </summary>
        /// <param name="agendaAgendaItem"><see cref="AgendaAgendaItem"/> to represent.</param>
        public AgendaAgendaItemPreviewViewModel(AgendaAgendaItem agendaAgendaItem)
        {
            Position = agendaAgendaItem.Position;
            Name = agendaAgendaItem.Name;
            References = agendaAgendaItem.AgendaReferences.Select(reference => new AgendaReferencePreviewViewModel(reference));
            Actions = agendaAgendaItem.AgendaActions.Select(action => new AgendaActionPreviewViewModel(action));
            Id = agendaAgendaItem.Id;
        }

        /// <summary>
        /// Gets the position of the item.
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the details of references associated with the item.
        /// </summary>
        public IEnumerable<IReferencePreviewModel> References { get; }

        /// <summary>
        /// Gets the details of actions associated with the item.
        /// </summary>
        public IEnumerable<IActionPreviewModel> Actions { get; }

        /// <summary>
        /// Gets the styles to apply to the element.
        /// </summary>
        public ReportStyle Styles { get; }

        /// <summary>
        /// Gets the Id of the agenda item
        /// </summary>
        public int Id { get; }
    }
}
