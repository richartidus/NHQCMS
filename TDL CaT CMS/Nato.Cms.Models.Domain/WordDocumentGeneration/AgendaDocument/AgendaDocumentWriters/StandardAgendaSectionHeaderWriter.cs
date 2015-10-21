using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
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
