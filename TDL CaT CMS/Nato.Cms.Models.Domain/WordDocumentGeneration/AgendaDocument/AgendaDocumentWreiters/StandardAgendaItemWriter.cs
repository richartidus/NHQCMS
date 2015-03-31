using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BusinessLogicLayer.Reporting.WordDocumentGeneration.AgendaDocumentWriters.Interfaces;
using Borwell.Library.Xml.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Wordprocessing;
using NatoBusinessObjects.BasicObjects;

namespace BusinessLogicLayer.Reporting.WordDocumentGeneration.AgendaDocumentWriters
{
    class StandardAgendaItemWriter : IAgendaItemWriter
    {
        public List<Paragraph> WriteParagraph(AgendaItem agendaItem)
        {
            List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
            Paragraph agendaItemParagraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(agendaItem.AgendaItemTitle, AgendaDocumentStyleInformation.AgendaItemStyleId);
            agendaItemParagraphs.Add(agendaItemParagraph);
            return agendaItemParagraphs;
        }
    }
}
