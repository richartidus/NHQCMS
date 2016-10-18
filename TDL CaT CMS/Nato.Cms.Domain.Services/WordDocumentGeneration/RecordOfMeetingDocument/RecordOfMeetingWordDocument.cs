using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument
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
        private readonly IWordDocumentStyler _styler;

        /// <summary>
        /// The <see cref="UnitOfWork"/> to use.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordOfMeetingWordDocument"/> class.
        /// </summary>
        /// <param name="documentName">The document name to use.</param>
        /// <param name="wordDocument">The word document to populate.</param>
        /// <param name="unitOfWork">The <see cref="UnitOfWork"/> to use.</param>
        /// <param name="styler">The document styler to use.</param>
        /// <param name="documentBodyWriter">The document writer to use.</param>
        public RecordOfMeetingWordDocument(
            string documentName,
            WordprocessingDocumentFacade wordDocument,
            UnitOfWork unitOfWork,
            IWordDocumentStyler styler,
            RecordOfMeetingDocumentBodyWriter documentBodyWriter)
            : base(documentName, wordDocument)
        {
            _unitOfWork = unitOfWork;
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
            var footerCreator = new StandardNatoDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter());

            // Set hedaer.
            var headerCreator = new StandardNatoDocumentHeaderCreator();
            WordDocumentFacade.AppendHeader(headerCreator.CreateHeader(meeting.Releasability.DisplayName));

            // Append styles.
            _styler.AppendStylesToWordDocument(WordDocumentFacade);

            // Append numbering.
            var numberStyler = new AgendaDocumentNumberingStyler();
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
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph($"Record of the {NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting"));
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(string.Empty));
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph($"Held at {meeting.Location}"));
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(string.Empty));
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(DateTimeExtensions.FormattedDateRange(meeting.Start, meeting.End)));
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(string.Empty));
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
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(group.FullName ?? group.Name));
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(string.Empty));
        }

        /// <summary>
        /// Foramts the introduction text.
        /// </summary>
        /// <param name="introductionLine">The text to use.</param>
        /// <returns>The formatted introduction text.</returns>
        private Paragraph FormatIntroductionTextParagraph(string introductionLine)
        {
            // Have to create whole paragraph here as the run properties needed to be created here
            Paragraph paragraph = new Paragraph();
            Run paragraphRun = new Run();
            Text runText = new Text(introductionLine);
            paragraphRun.AppendChild<Text>(runText);
            paragraph.AppendChild<Run>(paragraphRun);
            RunProperties b = new RunProperties();

            // center justification, arial 14 font size
            paragraph.ParagraphProperties = new ParagraphProperties();
            paragraph.ParagraphProperties.Justification = new Justification { Val = JustificationValues.Center };
            b.AppendChild<Bold>(new Bold());
            b.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            b.AppendChild<FontSize>(new FontSize { Val = "28" });
            paragraphRun.PrependChild<RunProperties>(b);
            return paragraph;
        }
    }
}
