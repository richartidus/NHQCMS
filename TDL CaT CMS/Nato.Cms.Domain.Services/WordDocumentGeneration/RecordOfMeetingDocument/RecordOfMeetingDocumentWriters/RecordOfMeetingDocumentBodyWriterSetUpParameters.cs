using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    class RecordOfMeetingDocumentBodyWriterSetUpParameters
    {
        public IROMSectionHeaderWriter RecordOfMeetingSectionHeaderWriter { get; set; }

        public IROMAgendaItemWriter RecordOfMeetingAgendaItemWriter { get; set; }

        public IROMReferenceWriter RecordOfMeetingReferenceWriter { get; set; }

        public IROMActionWriter RecordOfMeetingActionWriter { get; set; }

        public IROMMeetingActionItemWriter RecordOfMeetingMeetingActionItemWriter { get; set; }
    }
}
