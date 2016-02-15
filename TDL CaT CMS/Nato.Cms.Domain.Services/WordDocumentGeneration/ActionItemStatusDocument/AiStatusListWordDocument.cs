using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItemStatusDocument
{
    internal class AiStatusListWordDocument : DocumentWriterBase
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
            StandardNatoDocumentFooterCreator footerCreator = new StandardNatoDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter());
            StandardNatoDocumentHeaderCreator headerCreator = new StandardNatoDocumentHeaderCreator();
            WordDocumentFacade.AppendHeader(headerCreator.CreateHeader(m_releasability));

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
