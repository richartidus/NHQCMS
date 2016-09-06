using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    public class RecordOfMeetingDocumentBodyWriterSetUpParameters
    {
        public IROMSectionHeaderWriter RecordOfMeetingSectionHeaderWriter { get; set; }

        public IROMAgendaItemWriter RecordOfMeetingAgendaItemWriter { get; set; }

        public IROMReferenceWriter RecordOfMeetingReferenceWriter { get; set; }

        public IROMActionWriter RecordOfMeetingActionWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordActionItem"/>s.
        /// </summary>
        public IRecordActionItemWriter RecordActionItemWriter { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/>.
        /// </summary>
        public Meeting Meeting { get; set; }
    }
}
