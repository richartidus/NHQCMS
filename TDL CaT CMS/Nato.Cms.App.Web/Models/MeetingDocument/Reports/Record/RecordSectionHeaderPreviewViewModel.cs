using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record
{
    /// <summary>
    /// View model for <see cref="RecordSectionHeader"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class RecordSectionHeaderPreviewViewModel : ISectionHeaderPreviewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderPreviewViewModel"/> class.
        /// </summary>
        /// <param name="sectionHeader"><see cref="RecordSectionHeader"/> to represent.</param>
        public RecordSectionHeaderPreviewViewModel(RecordSectionHeader sectionHeader)
        {
            Id = sectionHeader.Id;
            Position = sectionHeader.Position;
            Name = sectionHeader.Name;
            AgendaItems = sectionHeader.RecordAgendaItems.Select(agendaItem => new RecordAgendaItemPreviewViewModel(agendaItem));

            if (sectionHeader.AllDiscussed)
            {
                Styles |= ReportStyle.Discussed;
            }

            if (sectionHeader.State == AgendaItemElementState.Closed)
            {
                Styles |= ReportStyle.Closed;
            }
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