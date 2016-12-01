using System.Collections.Generic;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem
{
    /// <summary>
    /// Action Item Status List document writer.
    /// </summary>
    public class ActionItemWordDocument : DocumentWriterBase
    {
        /// <summary>
        /// The document writer to use.
        /// </summary>
        private readonly ActionItemDocumentBodyWriter _documentBodyWriter;

        /// <summary>
        /// The document styler to use.
        /// </summary>
        private readonly IDocumentStyler _styler;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemWordDocument"/> class.
        /// </summary>
        /// <param name="documentName">The document name to use.</param>
        /// <param name="wordDocument">The word document to populate.</param>
        /// <param name="styler">The document styler to use.</param>
        /// <param name="documentBodyWriter">The document writer to use.</param>
        public ActionItemWordDocument(
            string documentName,
            WordprocessingDocumentFacade wordDocument,
            IDocumentStyler styler,
            ActionItemDocumentBodyWriter documentBodyWriter)
            : base(documentName, wordDocument)
        {
            _styler = styler;
            _documentBodyWriter = documentBodyWriter;
        }

        /// <summary>
        /// Writes to the body of the Action Item Status List document.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Action Item Status List.</param>
        /// <param name="meetingActionItems">Tbe <see cref="BaseActionItem"/>s of the <see cref="Meeting"/>.</param>
        internal void WriteActionItemStatusListDocument(Meeting meeting, IEnumerable<BaseActionItem> meetingActionItems)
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
            _documentBodyWriter.WriteDocumentBody(WordDocumentFacade, meeting, meetingActionItems);
        }
    }
}
