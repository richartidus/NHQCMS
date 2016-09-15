using System.Collections.Generic;
using System.Globalization;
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
            // Set header and footer.
            var footerCreator = new StandardNatoDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter());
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
            /*      An example of the introduction text that was added to the hand craft documents
                        CONSULTATION, COMMAND AND CONTROL BOARD (C3B)
                COMMUNICATION AND INFORMATION SERVICES CAPABILITY PANEL (CIS CaP)

                        TACTICAL DATA LINK CAPABILITY TEAM (TDL CaT)
                                5th TDL CaT Meeting
                                Draft Agenda Chg 2
                        NATO HQ, Brussels, 18 – 20 February 2013
            */
            var headerlines = GetHeaderIntroductionTextForGroup(meeting.Group);
            headerlines.Reverse();
            foreach (var line in headerlines)
            {
                WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(line));
            }

            WordDocumentFacade.AppendParagraph(new Paragraph());

            string meetingLine = "{0} " + meeting.Group.Name + " Meeting";
            string meetingNumberWithSuperScript = NumberOrdinal.Ordinal(meeting.Number);
            WordDocumentFacade.AppendParagraph(
                FormatIntroductionTextParagraph(string.Format(meetingLine, meetingNumberWithSuperScript)));
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph("Record of the Meeting"));

            WordDocumentFacade.AppendParagraph(new Paragraph());

            string meetingDatesAndLocation = default(string);

            if (meeting.Start.Month == meeting.End.Month)
            {
                meetingDatesAndLocation = string.Format(
                    "({0:D2} - {1:D2} {2} {3}, {4})",
                    meeting.Start.Day,
                    meeting.End.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(meeting.Start.Month),
                    meeting.Start.Year,
                    meeting.Location);
            }
            else
            {
                meetingDatesAndLocation = string.Format(
                    "({0:D2} {1} - {2:D2} {3} {4}, {5})",
                    meeting.Start.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(meeting.Start.Month),
                    meeting.End.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(meeting.End.Month),
                    meeting.Start.Year,
                    meeting.Location);
            }

            WordDocumentFacade.AppendParagraph(FormatSmallIntroductionTextParagraph(meetingDatesAndLocation));
        }

        /// <summary>
        /// Foramts a small paragraph.
        /// </summary>
        /// <param name="agendaIntroductionLine">The text to use.</param>
        /// <returns>The formatted small paragraph.</returns>
        private Paragraph FormatSmallIntroductionTextParagraph(string agendaIntroductionLine)
        {
            // Have to create whole paragraph here as the run properties needed to be created here
            Paragraph paragraph = new Paragraph();
            Run paragraphRun = new Run();
            Text runText = new Text(agendaIntroductionLine);
            paragraphRun.AppendChild<Text>(runText);
            paragraph.AppendChild<Run>(paragraphRun);
            RunProperties b = new RunProperties();
            paragraph.ParagraphProperties = new ParagraphProperties();
            paragraph.ParagraphProperties.Justification = new Justification { Val = JustificationValues.Center };
            b.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            b.AppendChild<FontSize>(new FontSize { Val = "24" });
            paragraphRun.PrependChild<RunProperties>(b);

            return paragraph;
        }

        /// <summary>
        /// Gets the header introduction text.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> of the <see cref="Meeting"/>.</param>
        /// <param name="headerIntroductionLines">The header introduction lines already added.</param>
        /// <returns>The header introduction text.</returns>
        private List<string> GetHeaderIntroductionTextForGroup(Group group, List<string> headerIntroductionLines = null)
        {
            if (headerIntroductionLines == null)
            {
                headerIntroductionLines = new List<string>();
            }

            // add group details to list
            if (group.FullName != null)
            {
                headerIntroductionLines.Add(group.FullName);
            }
            else
            {
                headerIntroductionLines.Add(group.Name);
            }

            if (group.Parent != null)
            {
                return GetHeaderIntroductionTextForGroup(group.Parent, headerIntroductionLines);
            }

            return headerIntroductionLines;
        }

        /// <summary>
        /// Foramts the introduction text.
        /// </summary>
        /// <param name="agendaIntroductionLine">The text to use.</param>
        /// <returns>The formatted introduction text.</returns>
        private Paragraph FormatIntroductionTextParagraph(string agendaIntroductionLine)
        {
            // Have to create whole paragraph here as the run properties needed to be created here
            Paragraph paragraph = new Paragraph();
            Run paragraphRun = new Run();
            Text runText = new Text(agendaIntroductionLine);
            paragraphRun.AppendChild<Text>(runText);
            paragraph.AppendChild<Run>(paragraphRun);
            RunProperties b = new RunProperties();

            // center justification, arial 14 font size
            paragraph.ParagraphProperties = new ParagraphProperties();
            paragraph.ParagraphProperties.Justification = new Justification { Val = JustificationValues.Center };
            b.AppendChild<Bold>(new Bold());
            b.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            b.AppendChild<FontSize>(new FontSize { Val = "24" });
            paragraphRun.PrependChild<RunProperties>(b);
            return paragraph;
        }
    }
}
