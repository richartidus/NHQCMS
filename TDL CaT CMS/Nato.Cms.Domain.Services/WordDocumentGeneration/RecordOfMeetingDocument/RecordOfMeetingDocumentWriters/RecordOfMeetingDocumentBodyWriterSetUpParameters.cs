using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    public class RecordOfMeetingDocumentBodyWriterSetUpParameters
    {
        public IROMSectionHeaderWriter RecordOfMeetingSectionHeaderWriter { get; set; }

        public IROMAgendaItemWriter RecordOfMeetingAgendaItemWriter { get; set; }

        public IROMReferenceWriter RecordOfMeetingReferenceWriter { get; set; }

        public IROMActionWriter RecordOfMeetingActionWriter { get; set; }

        public IROMMeetingActionItemWriter RecordOfMeetingMeetingActionItemWriter { get; set; }

        public Meeting Meeting { get; set; }
    }
}
