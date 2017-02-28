using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record
{
    /// <summary>
    /// View model for <see cref="RecordSectionHeader"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class RecordSectionHeaderPreviewViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderPreviewViewModel"/> class.
        /// </summary>
        /// <param name="sectionHeader"><see cref="RecordSectionHeader"/> to represent.</param>
        public RecordSectionHeaderPreviewViewModel(RecordSectionHeader sectionHeader)
        {
            Position = sectionHeader.Position;
            Name = sectionHeader.Name;
            AllDiscussed = sectionHeader.AllDiscussed;
            Closed = sectionHeader.State == AgendaItemElementState.Closed;
            AgendaItems = sectionHeader.RecordAgendaItems.Select(agendaItem => new RecordAgendaItemPreviewViewModel(agendaItem));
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
        /// Gets a value indicating whether all child items have been discussed.
        /// </summary>
        public bool AllDiscussed { get; }

        /// <summary>
        /// Gets a value indicating whether the item has been closed.
        /// </summary>
        public bool Closed { get; }

        /// <summary>
        /// Gets the details of agenda items associated with the item.
        /// </summary>
        public IEnumerable<RecordAgendaItemPreviewViewModel> AgendaItems { get; }
    }
}