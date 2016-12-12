using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.Attendance
{
    /// <summary>
    /// Attendance List document writer.
    /// </summary>
    public class AttendanceWordDocument : DocumentWriterBase
    {
        /// <summary>
        /// The document writer to use.
        /// </summary>
        private readonly AttendanceDocumentBodyWriter _documentBodyWriter;

        /// <summary>
        /// The document styler to use.
        /// </summary>
        private readonly IDocumentStyler _styler;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttendanceWordDocument"/> class.
        /// </summary>
        /// <param name="documentName">The document name to use.</param>
        /// <param name="wordDocument">The word document to populate.</param>
        /// <param name="styler">The document styler to use.</param>
        /// <param name="documentBodyWriter">The document writer to use.</param>
        public AttendanceWordDocument(
            string documentName,
            WordprocessingDocumentFacade wordDocument,
            IDocumentStyler styler,
            AttendanceDocumentBodyWriter documentBodyWriter)
            : base(documentName, wordDocument)
        {
            _styler = styler;
            _documentBodyWriter = documentBodyWriter;
        }

        /// <summary>
        /// Writes to the body of the Attendance List document.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Attendance List.</param>
        internal void WriteAttendanceListDocument(Meeting meeting)
        {
            // Set footer.
            var footerCreator = new StandardDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter("NATO UNCLASSIFIED"));

            // Set header.
            var headerCreator = new StandardDocumentHeaderCreator();
            var header = headerCreator.CreateHeader("NATO UNCLASSIFIED", meeting.Releasability.DisplayName);
            header.Append(WordprocessingMLHelper.QuickParagraphCreateWithStyle(DocumentName, StandardDocumentStyleInformation.TitleHeaderStyleId));
            WordDocumentFacade.AppendHeader(header);

            // Append styles.
            _styler.AppendStylesToDocument(WordDocumentFacade, "Calibri", "22");

            // Write document body.
            _documentBodyWriter.WriteDocumentBody(WordDocumentFacade, meeting);
        }
    }
}
