using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting
{
    /// <summary>
    /// Writers for a Record of Meeting.
    /// </summary>
    public class RecordOfMeetingDocumentBodyWriterSetUpParameters
    {
        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordSectionHeader"/>s.
        /// </summary>
        public IDocumentContentWriter<RecordSectionHeader> RecordOfMeetingSectionHeaderWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordAgendaItem"/>s.
        /// </summary>
        public IDocumentContentWriter<RecordAgendaItem> RecordOfMeetingAgendaItemWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordReference"/>s.
        /// </summary>
        public IDocumentContentWriter<RecordReference> RecordOfMeetingReferenceWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordAction"/>s.
        /// </summary>
        public IDocumentContentWriter<RecordAction> RecordOfMeetingActionWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordActionItem"/>s.
        /// </summary>
        public IDocumentContentWriter<RecordActionItem> RecordOfMeetingActionItemWriter { get; set; }
    }
}
