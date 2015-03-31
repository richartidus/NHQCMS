using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Library.Xml.DocumentGeneration;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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
