using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters
{
    class HyperlinkedActionItemReferenceWriter : IActionItemReferenceWriter
    {
        private const string m_refStyleId = "hyperlinkAiReference";
        private XDocument m_aiReport = default(XDocument);
        private WordprocessingDocumentFacade m_wordDocument = default(WordprocessingDocumentFacade);

        public HyperlinkedActionItemReferenceWriter(XDocument aiReport, WordprocessingDocumentFacade wordDocument)
        {
            m_aiReport = aiReport;
            m_wordDocument = wordDocument;
        }

        public Style ReferenceStyle()
        {
            return new Style(
                new RunProperties()
                {
                    Color = new Color() { Val = "0000FF" },
                    Underline = new Underline() { Val = UnderlineValues.Single }
                }
                ) { StyleId = m_refStyleId };
        }

        public Paragraph WriteParagraph(string reference)
        {
            string fileLocationRelativeToDocument = string.Format(@"../../{0}/{1}.{2}", MeetingZipDirectoryStructure.AgendaDirectory_Agenda, AgendaDocumentFactory.DetermineWordFileName(m_aiReport.Root.Attribute("MeetingNumber").Value), "docx");
            Uri fileUri = new Uri(string.Format("{0}#{1}", fileLocationRelativeToDocument, reference), UriKind.RelativeOrAbsolute);

            HyperlinkRelationship hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(fileUri, true, "ai" + reference.GetHashCode());

            Paragraph paragraph = new Paragraph();
            paragraph.ParagraphProperties = new ParagraphProperties();
            paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId() { Val = m_refStyleId };
            Hyperlink actionLink = new Hyperlink() { Id = hlRelationship.Id };
            Run airef = new Run();

            airef.AppendChild<Text>(new Text(reference));
            actionLink.AppendChild<Run>(airef);

            paragraph.AppendChild<BookmarkStart>(new BookmarkStart() { Id = "ai_" + reference.GetHashCode(), Name = reference });
            paragraph.AppendChild<Hyperlink>(actionLink);
            paragraph.AppendChild<BookmarkEnd>(new BookmarkEnd() { Id = "ai_" + reference.GetHashCode() });

            return paragraph;
        }
    }
}
