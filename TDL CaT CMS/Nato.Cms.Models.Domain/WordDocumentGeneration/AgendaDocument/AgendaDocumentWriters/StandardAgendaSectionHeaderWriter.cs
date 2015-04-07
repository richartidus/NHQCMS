using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters
{
    class StandardAgendaSectionHeaderWriter : ISectionHeaderWriter
    {
        public List<Paragraph> WriteParagraph(SectionHeader header)
        {
            List<Paragraph> sectionHeaderParagraph = new List<Paragraph>();
            sectionHeaderParagraph.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(header.Name, AgendaDocumentStyleInformation.SectionHeaderStyleId));
            return sectionHeaderParagraph;
        }
    }
}
