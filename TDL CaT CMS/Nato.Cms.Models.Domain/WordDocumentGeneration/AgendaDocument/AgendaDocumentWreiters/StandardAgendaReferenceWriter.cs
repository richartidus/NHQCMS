using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Library.Xml.DocumentGeneration;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters
{
    class StandardAgendaReferenceWriter : IAgendaReferenceWriter
    {
        private Agenda m_Agenda = default(Agenda);

        public StandardAgendaReferenceWriter(Agenda agenda)
        {
            m_Agenda = agenda;
        }

        public List<Paragraph> WriteParagraph(AgendaReferences reference)
        {
            List<Paragraph> referenceParagraphs = new List<Paragraph>();
            Paragraph referenceParagraph = default(Paragraph);
            if (reference.AgendaItem.Section_Header.MeetingId == m_Agenda.MeetingId)
            {
                referenceParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(reference.Document.Title, AgendaDocumentStyleInformation.NewAgendaReferenceStyleId);
            }
            else
            {
                referenceParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(reference.Document.Title, AgendaDocumentStyleInformation.AgendaReferenceStyleId);
            }
            referenceParagraphs.Add(referenceParagraph);
            return referenceParagraphs;
        }
    }
}
