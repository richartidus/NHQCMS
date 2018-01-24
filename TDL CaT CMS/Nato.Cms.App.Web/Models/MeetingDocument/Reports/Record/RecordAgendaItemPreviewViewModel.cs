using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record
{
    /// <summary>
    /// View model for <see cref="RecordAgendaItem"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class RecordAgendaItemPreviewViewModel : IAgendaItemPreviewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAgendaItemPreviewViewModel"/> class.
        /// </summary>
        /// <param name="agendaItem"><see cref="RecordAgendaItem"/> to represent.</param>
        public RecordAgendaItemPreviewViewModel(RecordAgendaItem agendaItem)
        {
            Position = agendaItem.Position;
            Name = agendaItem.Name;
            References = agendaItem.RecordReferences.Select(reference => new RecordReferencePreviewViewModel(reference));
            Actions = agendaItem.RecordActions.Select(action => new RecordActionPreviewViewModel(action));
            Id = agendaItem.Id;

            if (agendaItem.AllDiscussed)
            {
                Styles |= ReportStyle.Discussed;
            }

            if (agendaItem.State == AgendaItemElementState.Closed)
            {
                Styles |= ReportStyle.Closed;
            }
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
