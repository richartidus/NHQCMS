using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    /// <summary>
    /// Contains the information required by the agenda document body to write the body of the agenda to a word document body
    /// </summary>
    internal class AgendaDocumentBodyWriterSetUpParameters
    {
        public ISectionHeaderWriter SectionHeaderWriter { get; set; }

        public IAgendaItemWriter AgendaItemWriter { get; set; }

        public IMeetingActionWriter MeetingActionWriter { get; set; }

        public IAgendaReferenceWriter ReferenceWriter { get; set; }

        public IAgendaActionItemWriter ActionItemWriter { get; set; }
    }
}
