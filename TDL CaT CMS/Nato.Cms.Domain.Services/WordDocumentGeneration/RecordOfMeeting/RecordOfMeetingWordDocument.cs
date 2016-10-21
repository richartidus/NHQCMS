using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting
{
    /// <summary>
    /// Record of Meeting document writer.
    /// </summary>
    public class RecordOfMeetingWordDocument : DocumentWriterBase
    {
        /// <summary>
        /// The document writer to use.
        /// </summary>
        private readonly RecordOfMeetingDocumentBodyWriter _documentBodyWriter;

        /// <summary>
        /// The document styler to use.
        /// </summary>
        private readonly IDocumentStyler _styler;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordOfMeetingWordDocument"/> class.
        /// </summary>
        /// <param name="documentName">The document name to use.</param>
        /// <param name="wordDocument">The word document to populate.</param>
        /// <param name="styler">The document styler to use.</param>
        /// <param name="documentBodyWriter">The document writer to use.</param>
        public RecordOfMeetingWordDocument(
            string documentName,
            WordprocessingDocumentFacade wordDocument,
            IDocumentStyler styler,
            RecordOfMeetingDocumentBodyWriter documentBodyWriter)
            : base(documentName, wordDocument)
        {
            _styler = styler;
            _documentBodyWriter = documentBodyWriter;
        }

        /// <summary>
        /// Writes to the body of the Record of Meeting document.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Record of Meeting.</param>
        internal void WriteRecordOfMeetingDocument(Meeting meeting)
        {
            // Set footer.
            var footerCreator = new StandardDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter("NATO UNCLASSIFIED"));

            // Set hedaer.
            var headerCreator = new StandardDocumentHeaderCreator();
            WordDocumentFacade.AppendHeader(headerCreator.CreateHeader("NATO UNCLASSIFIED", meeting.Releasability.DisplayName));

            // Append styles.
            _styler.AppendStylesToDocument(WordDocumentFacade);

            // Append numbering.
            var numberStyler = new StandardDocumentNumberingStyler();
            numberStyler.SetUpNumberingDefinitionsPart(WordDocumentFacade);

            // Write introduction text.
            WriteIntroductionText(meeting);

            // Write document body.
            _documentBodyWriter.WriteDocumentBody(WordDocumentFacade, meeting);
        }

        /// <summary>
        /// Write the introduction text for a Record of Meeting document.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the Record of Meeting.</param>
        private void WriteIntroductionText(Meeting meeting)
        {
            AddHeaderIntroductionTextForGroup(meeting.Group);

            WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle(DocumentName, StandardDocumentStyleInformation.TitleStyleId));
            WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle(string.Empty, StandardDocumentStyleInformation.TitleStyleId));

            WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle($"Held at {meeting.Location}", StandardDocumentStyleInformation.TitleStyleId));
            WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle(string.Empty, StandardDocumentStyleInformation.TitleStyleId));

            WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle(DateTimeExtensions.FormattedDateRange(meeting.Start, meeting.End), StandardDocumentStyleInformation.TitleStyleId));
            WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle(string.Empty, StandardDocumentStyleInformation.TitleStyleId));
        }

        /// <summary>
        /// Add the header introduction text for a <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> of the <see cref="Meeting"/>.</param>
        private void AddHeaderIntroductionTextForGroup(Group group)
        {
            // If the group has a parent, add its details first.
            if (group.Parent != null)
            {
                AddHeaderIntroductionTextForGroup(group.Parent);
            }

            // Add group details.
            WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle(group.FullName ?? group.Name, StandardDocumentStyleInformation.TitleStyleId));
            WordDocumentFacade.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle(string.Empty, StandardDocumentStyleInformation.TitleStyleId));
        }
    }
}
