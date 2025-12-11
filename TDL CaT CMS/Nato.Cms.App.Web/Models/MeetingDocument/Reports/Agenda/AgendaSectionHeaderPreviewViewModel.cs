using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Agenda
{
    /// <summary>
    /// View model for <see cref="AgendaSectionHeader"/>s shown in an <see cref="Agenda"/> preview.
    /// </summary>
    public class AgendaSectionHeaderPreviewViewModel : ISectionHeaderPreviewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeaderPreviewViewModel"/> class.
        /// </summary>
        /// <param name="agendaSectionHeader"><see cref="AgendaSectionHeader"/> to represent.</param>
        public AgendaSectionHeaderPreviewViewModel(AgendaSectionHeader agendaSectionHeader)
        {
            Id = agendaSectionHeader.Id;
            Position = agendaSectionHeader.Position;
            Name = agendaSectionHeader.Name;
            AgendaItems = agendaSectionHeader.AgendaAgendaItems.Select(agendaItem => new AgendaAgendaItemPreviewViewModel(agendaItem));
        }

        public int Id { get; }

        /// <summary>
        /// Gets the position of the item.
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the details of agenda items associated with the item.
        /// </summary>
        public IEnumerable<IAgendaItemPreviewModel> AgendaItems { get; }

        /// <summary>
        /// Gets the styles to apply to the element.
        /// </summary>
        public ReportStyle Styles { get; }
    }
}