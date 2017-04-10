using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    /// <summary>
    /// Movement Record document writer.
    /// </summary>
    public class MovementRecordWordDocument : DocumentWriterBase
    {
        /// <summary>
        /// The document writer to use.
        /// </summary>
        private readonly MovementRecordDocumentBodyWriter _documentBodyWriter;

        /// <summary>
        /// The document styler to use.
        /// </summary>
        private readonly IDocumentStyler _styler;

        /// <summary>
        /// Initializes a new instance of the <see cref="MovementRecordWordDocument"/> class.
        /// </summary>
        /// <param name="documentName">The document name to use.</param>
        /// <param name="wordDocument">The word document to populate.</param>
        /// <param name="styler">The document styler to use.</param>
        /// <param name="documentBodyWriter">The document writer to use.</param>
        public MovementRecordWordDocument(
            string documentName,
            WordprocessingDocumentFacade wordDocument,
            IDocumentStyler styler,
            MovementRecordDocumentBodyWriter documentBodyWriter)
            : base(documentName, wordDocument)
        {
            _styler = styler;
            _documentBodyWriter = documentBodyWriter;
        }

        /// <summary>
        /// Writes to the body of the Movement Record document.
        /// </summary>
        /// <param name="movementRecord">The <see cref="MovementRecordModel"/> to use.</param>
        public void WriteMovementRecordDocument(MovementRecordModel movementRecord)
        {
            // Set footer.
            var footerCreator = new StandardDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter("NATO UNCLASSIFIED"));

            // Set header.
            var headerCreator = new StandardDocumentHeaderCreator();
            var header = headerCreator.CreateHeader("NATO UNCLASSIFIED", movementRecord.Meeting.Releasability.DisplayName);
            header.Append(WordprocessingMLHelper.QuickParagraphCreateWithStyle(DocumentName, StandardDocumentStyleInformation.TitleHeaderStyleId));
            WordDocumentFacade.AppendHeader(header);

            // Append styles.
            _styler.AppendStylesToDocument(WordDocumentFacade, "Calibri", "20");

            // Write document body.
            _documentBodyWriter.WriteDocumentBody(WordDocumentFacade, movementRecord);
        }
    }
}
