using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    internal class StandardAgendaSectionHeaderWriter : ISectionHeaderWriter
    {
        public List<Paragraph> WriteParagraph(SectionHeader header)
        {
            List<Paragraph> sectionHeaderParagraph = new List<Paragraph>();
            var section = header.Name.ToUpper();
            sectionHeaderParagraph.Add(
                WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                    section, 
                    AgendaDocumentStyleInformation.SectionHeaderStyleId));
            return sectionHeaderParagraph;
        }
    }
}
