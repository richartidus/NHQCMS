using System;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem
{
    public class AiStatusListWordDocument
        : DocumentWriterBase,
            IDocumentWriter,
            IDisposable
    {
        private readonly ActionItemDocumentBodyWriter bodyWriter;

        private readonly string m_releasability;

        private XDocument m_aiReport = default(XDocument);

        public AiStatusListWordDocument(
            string documentName,
            string releasability,
            XDocument aiReport,
            WordprocessingDocumentFacade wordDocument,
            ActionItemDocumentBodyWriter writer)
            : base(documentName, wordDocument)
        {
            m_aiReport = aiReport;
            bodyWriter = writer;
            m_releasability = releasability;
        }

        internal void WriteActionItemReport()
        {
            // set header and footer
            StandardDocumentFooterCreator footerCreator = new StandardDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter("NATO UNCLASSIFIED"));
            StandardDocumentHeaderCreator headerCreator = new StandardDocumentHeaderCreator();
            WordDocumentFacade.AppendHeader(headerCreator.CreateHeader("NATO UNCLASSIFIED", m_releasability));

            WordDocumentFacade.AppendStyle(
                new Style(
                    new ParagraphProperties()
                    {
                        Justification = new Justification() { Val = JustificationValues.Center }
                    },
                    new RunProperties() { Bold = new Bold() { Val = true }, FontSize = new FontSize() { Val = "48" } })
                {
                    StyleId = "header"
                });

            // Add document information to top of document
            WordDocumentFacade.AppendParagraph(
                WordprocessingMLHelper.QuickParagraphCreateWithStyle(DocumentName, "header"));

            bodyWriter.WriteDocumentBody(m_aiReport, WordDocumentFacade);
        }
    }
}
