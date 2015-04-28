using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters
{
    /// <summary>
    /// Contains the information required by the agenda document body to write the body of the agenda to a word document body
    /// </summary>
    class AgendaDocumentBodyWriterSetUpParameters
    {
        public ISectionHeaderWriter SectionHeaderWriter { get; set; }

        public IAgendaItemWriter AgendaItemWriter { get; set; }

        public IMeetingActionWriter MeetingActionWriter { get; set; }

        public IAgendaReferenceWriter ReferenceWriter { get; set; }

        public IAgendaActionItemWriter ActionItemWriter { get; set; }
    }
}
