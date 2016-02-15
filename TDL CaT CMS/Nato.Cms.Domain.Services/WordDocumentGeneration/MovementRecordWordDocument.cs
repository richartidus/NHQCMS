using System;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    public class MovementRecordWordDocument : DocumentWriterBase
    {
        private readonly MovementRecordDocumentBodyWriter m_bodyWriter;

        private readonly string m_releasability;

        public MovementRecordWordDocument(
            string documentName, 
            string releasability, 
            WordprocessingDocumentFacade document, 
            MovementRecordDocumentBodyWriter bodyWriter)
            : base(documentName, document)
        {
            m_bodyWriter = bodyWriter;
            m_releasability = releasability;
        }

        public void WriteMovementRecord(XDocument movementRecord, UnitOfWork unitOfWork, bool withLinks)
        {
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

            WordDocumentFacade.AppendStyle(
                new Style(
                    new ParagraphProperties()
                    {
                        Justification = new Justification() { Val = JustificationValues.Center }
                    }, 
                    new RunProperties() { Bold = new Bold() { Val = true }, FontSize = new FontSize() { Val = "36" } })
                {
                    StyleId = "asofHeading"
                });
            WordDocumentFacade.AppendParagraph(
                WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                    string.Format("{0}", DateTime.Now.ToString("dd MMMM yyyy")), 
                    "asofHeading"));

            // Write the main document body
            m_bodyWriter.WriteDocumentBody(movementRecord, WordDocumentFacade, unitOfWork, withLinks);
        }
    }
}
