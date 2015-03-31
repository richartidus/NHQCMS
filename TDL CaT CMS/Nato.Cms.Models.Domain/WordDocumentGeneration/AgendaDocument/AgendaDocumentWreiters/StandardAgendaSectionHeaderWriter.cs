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
    class StandardAgendaSectionHeaderWriter : ISectionHeaderWriter
    {
        public List<Paragraph> WriteParagraph(SectionHeader header)
        {
            List<Paragraph> sectionHeaderParagraph = new List<Paragraph>();
            sectionHeaderParagraph.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(header.SectionTitle, AgendaDocumentStyleInformation.SectionHeaderStyleId));
            return sectionHeaderParagraph;
        }
    }
}
