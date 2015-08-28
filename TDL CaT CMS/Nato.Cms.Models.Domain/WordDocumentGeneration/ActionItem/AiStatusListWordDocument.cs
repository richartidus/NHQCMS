using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters
{
    public class AiStatusListWordDocument : DocumentWriterBase, IDocumentWriter, IDisposable
    {

        XDocument m_aiReport = default(XDocument);

        private readonly ActionItemDocumentBodyWriter bodyWriter;

        private readonly string m_releasability;

        public AiStatusListWordDocument(string documentName, string releasability, XDocument aiReport, WordprocessingDocumentFacade wordDocument, ActionItemDocumentBodyWriter writer)
            : base(documentName, wordDocument)
        {
            m_aiReport = aiReport;
            bodyWriter = writer;
            m_releasability = releasability;
        }


        internal void WriteActionItemReport()
        {
            //set header and footer
            StandardNatoDocumentFooterCreator footerCreator = new StandardNatoDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter());
            StandardNatoDocumentHeaderCreator headerCreator = new StandardNatoDocumentHeaderCreator();
            WordDocumentFacade.AppendHeader(headerCreator.CreateHeader(m_releasability));

            WordDocumentFacade.AppendStyle(new Style(new ParagraphProperties() { Justification = new Justification() { Val = JustificationValues.Center } }, new RunProperties() { Bold = new Bold() { Val = true }, FontSize = new FontSize() { Val = "48" } }) { StyleId = "header" });
            //Add document information to top of document
            this.WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle(this.DocumentName, "header"));

            bodyWriter.WriteDocumentBody(m_aiReport, WordDocumentFacade);
        }
    }
}
