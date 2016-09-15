using System;
using System.Collections.Generic;
using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    public class AgendaWordDocument
        : DocumentWriterBase,
            IDocumentWriter,
            IDisposable
    {
        private readonly string m_releasability;

        /// <summary>
        /// List of <see cref="AgendaActionItem"/> that belong to the agenda.
        /// </summary>
        private readonly IEnumerable<AgendaActionItem> _agendaActionItems;

        private Agenda m_Agenda = default(Agenda);

        private AgendaDocumentBodyWriter m_documentBodyWriter = default(AgendaDocumentBodyWriter);

        private IWordDocumentStyler m_documentStyler = default(IWordDocumentStyler);

        internal AgendaWordDocument(
            Agenda agenda,
            string releasability,
            IEnumerable<AgendaActionItem> agendaActionItems,
            string documentName,
            IWordDocumentStyler documentStyler,
            AgendaDocumentBodyWriter documentBodyWriter,
            WordprocessingDocumentFacade wordDocument)
            : base(documentName, wordDocument)
        {
            m_documentBodyWriter = documentBodyWriter;
            m_Agenda = agenda;
            m_documentStyler = documentStyler;
            _agendaActionItems = agendaActionItems;
            m_releasability = releasability;
        }

        /// <summary>
        /// Writes the word document
        /// </summary>
        internal void WriteAgendaDocument(Group group)
        {
            // set header and footer
            StandardNatoDocumentFooterCreator footerCreator = new StandardNatoDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter(CreateNote()));
            StandardNatoDocumentHeaderCreator headerCreator = new StandardNatoDocumentHeaderCreator();
            WordDocumentFacade.AppendHeader(headerCreator.CreateHeader(m_releasability));

            // append styles
            m_documentStyler.AppendStylesToWordDocument(WordDocumentFacade);

            // append numbering
            AgendaDocumentNumberingStyler numberStyler = new AgendaDocumentNumberingStyler();
            numberStyler.SetUpNumberingDefinitionsPart(WordDocumentFacade);

            // write intro
            WriteIntroductionText(group);

            // write document body
            m_documentBodyWriter.WriteDocumentBody(m_Agenda, _agendaActionItems, WordDocumentFacade);
        }

        /// <summary>
        /// Produces the first line of the footer
        /// </summary>
        /// <returns>The first line with correct styling of the footer</returns>
        private Paragraph CreateNote()
        {
            Paragraph firstLineParagraph = new Paragraph();
            firstLineParagraph.ParagraphProperties = new ParagraphProperties();
            firstLineParagraph.ParagraphProperties.Justification = new Justification { Val = JustificationValues.Left };

            Run topStrike = new Run();
            topStrike.RunProperties = new RunProperties();
            topStrike.RunProperties.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            topStrike.RunProperties.AppendChild<FontSize>(new FontSize { Val = "16" });
            topStrike.AppendChild<Text>(new Text("_______________________________________"));
            topStrike.Append(new Break());

            Run firstLineRun = new Run();
            firstLineRun.RunProperties = new RunProperties();
            firstLineRun.RunProperties.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            firstLineRun.RunProperties.AppendChild<FontSize>(new FontSize { Val = "16" });
            firstLineRun.AppendChild<Text>(
                new Text("Note: New References are highlighted ") { Space = SpaceProcessingModeValues.Preserve });

            Run firstLineRunBold = new Run();
            firstLineRunBold.RunProperties = new RunProperties();
            firstLineRunBold.RunProperties.AppendChild<Bold>(new Bold());
            firstLineRunBold.RunProperties.AppendChild<Italic>(new Italic());
            firstLineRunBold.RunProperties.AppendChild<RunFonts>(new RunFonts { Ascii = "Arial" });
            firstLineRunBold.RunProperties.AppendChild<FontSize>(new FontSize { Val = "16" });
            firstLineRunBold.AppendChild<Text>(new Text("Bold Italic"));

            firstLineParagraph.AppendChild<Run>(topStrike);
            firstLineParagraph.AppendChild<Run>(firstLineRun);
            firstLineParagraph.AppendChild<Run>(firstLineRunBold);

            return firstLineParagraph;
        }

        private void WriteIntroductionText(Group group)
        {
            /*      An example of the introduction text that was added to the hand craft documents
                        CONSULTATION, COMMAND AND CONTROL BOARD (C3B)
                COMMUNICATION AND INFORMATION SERVICES CAPABILITY PANEL (CIS CaP)

                      TACTICAL DATA LINK CAPABILITY TEAM (TDL CaT)
                                5th TDL CaT Meeting
                                    Draft Agenda
                       18 – 20 February 2013, NATO HQ, Brussels
            */
            string meetingLine = "{0} " + group.Name + " Meeting";
            string meetingSubLine = "DRAFT Agenda";
            string meetingDatesAndLocation = default(string);

            if (m_Agenda.Meeting.Start.Month == m_Agenda.Meeting.End.Month)
            {
                meetingDatesAndLocation = string.Format(
                    "({0:D2} - {1:D2} {2} {3}, {4})",
                    m_Agenda.Meeting.Start.Day,
                    m_Agenda.Meeting.End.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m_Agenda.Meeting.Start.Month),
                    m_Agenda.Meeting.Start.Year,
                    m_Agenda.Meeting.Location);
            }
            else
            {
                meetingDatesAndLocation = string.Format(
                    "({0:D2} {1} - {2:D2} {3} {4}, {5})",
                    m_Agenda.Meeting.Start.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m_Agenda.Meeting.Start.Month),
                    m_Agenda.Meeting.End.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m_Agenda.Meeting.End.Month),
                    m_Agenda.Meeting.Start.Year,
                    m_Agenda.Meeting.Location);
            }

            var headerlines = GetHeaderIntroductionTextForGroup(group);
            headerlines.Reverse();
            foreach (var line in headerlines)
            {
                WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(line));
            }

            WordDocumentFacade.AppendParagraph(new Paragraph());

            string meetingNumberWithSuperScript = NumberOrdinal.Ordinal(m_Agenda.Meeting.Number);
            WordDocumentFacade.AppendParagraph(
                FormatIntroductionTextParagraph(string.Format(meetingLine, meetingNumberWithSuperScript)));
            WordDocumentFacade.AppendParagraph(
                FormatIntroductionTextParagraph(string.Format(meetingSubLine, meetingNumberWithSuperScript)));

            WordDocumentFacade.AppendParagraph(new Paragraph());

            WordDocumentFacade.AppendParagraph(FormatSmallIntroductionTextParagraph(meetingDatesAndLocation));
        }

        /// <summary>
        /// Gets the header introduction text
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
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
    }
}
