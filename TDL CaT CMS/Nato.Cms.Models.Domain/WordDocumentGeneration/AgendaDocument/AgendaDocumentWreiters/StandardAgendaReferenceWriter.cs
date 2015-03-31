using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BusinessLogicLayer.Reporting.WordDocumentGeneration.AgendaDocumentWriters.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using NatoBusinessObjects.BasicObjects;
using Borwell.Library.Xml.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters
{
    class StandardAgendaReferenceWriter : IAgendaReferenceWriter
    {


        private Agenda m_Agenda = default(Agenda);

        public StandardAgendaReferenceWriter(Agenda agenda)
        {
            m_Agenda = agenda;
        }

        public List<Paragraph> WriteParagraph(AgendaReference reference)
        {
            List<Paragraph> referenceParagraphs = new List<Paragraph>();
            Paragraph referenceParagraph = default(Paragraph);
            if (reference.Document.MeetingID == m_Agenda.Meeting.MeetingID)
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
