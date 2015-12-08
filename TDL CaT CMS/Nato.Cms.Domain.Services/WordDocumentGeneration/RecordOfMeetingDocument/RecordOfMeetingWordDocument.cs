using System;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument
{
    public class RecordOfMeetingWordDocument : DocumentWriterBase
    {
        private readonly UnitOfWork m_unitOfWork;
        private readonly Meeting m_meeting;
        private readonly IWordDocumentStyler m_styler;
        private readonly RecordOfMeetingDocumentBodyWriter m_documentBodyWriter;

        public RecordOfMeetingWordDocument(UnitOfWork unitOfWork, Meeting meeting, string documentName, IWordDocumentStyler styler, RecordOfMeetingDocumentBodyWriter documentBodyWriter, WordprocessingDocumentFacade wordDocument) 
            : base(documentName, wordDocument)
        {
            m_unitOfWork         = unitOfWork;
            m_meeting            = meeting;
            m_styler             = styler;
            m_documentBodyWriter = documentBodyWriter;
        }

        /// <summary>
        /// Writes the Record of Meeting Word document for a group
        /// </summary>
        internal void WriteRecordOfMeetingDocument(Group group)
        {
            //set header and footer
            var footerCreator = new StandardNatoDocumentFooterCreator();
            WordDocumentFacade.AppendFooter(footerCreator.CreateFooter());
            var headerCreator = new StandardNatoDocumentHeaderCreator();
            WordDocumentFacade.AppendHeader(headerCreator.CreateHeader(GetReleasability()));

            //append styles
            m_styler.AppendStylesToWordDocument(WordDocumentFacade);

            //append numbering
            var numberStyler = new AgendaDocumentNumberingStyler();
            numberStyler.SetUpNumberingDefinitionsPart(WordDocumentFacade);

            //write intro
            WriteIntroductionText(group);

            //write document body
            m_documentBodyWriter.WriteDocumentBody(WordDocumentFacade);
        }

        /// <summary>
        /// Get the Releasability of the Meeting
        /// </summary>
        /// <returns>Meeting releasability name</returns>
        private string GetReleasability()
        {
            var returnValue = default(string);

            var releasability =
                m_unitOfWork.GetRepository<AgendaReleasability>()
                    .Get()
                    .FirstOrDefault(a => a.Meeting.Id == m_meeting.Id);

            returnValue = releasability == null ? "NATO Only" : releasability.Releasability.DisplayName;

            return returnValue;
        }

        private void WriteIntroductionText(Group group)
        {
            /*      An example of the introduction text that was added to the hand craft documents
                        CONSULTATION, COMMAND AND CONTROL BOARD (C3B)
                COMMUNICATION AND INFORMATION SERVICES CAPABILITY PANEL (CIS CaP)
                
                        TACTICAL DATA LINK CAPABILITY TEAM (TDL CaT)
                                5th TDL CaT Meeting
                                Draft Agenda Chg 2
                        NATO HQ, Brussels, 18 – 20 February 2013
            */

            const string C3BLine = @"CONSULTATION, COMMAND AND CONTROL BOARD (C3B)";
            const string CisCapLine = @"COMMUNICATION AND INFORMATION SERVICES CAPABILITY PANEL (CIS CaP)";
            string meetingLine = "{0} " + group.Name + " Meeting";
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(C3BLine));
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(CisCapLine));

            string meetingNumberWithSuperScript = NumberOrdinal.Ordinal(m_meeting.Number);
            WordDocumentFacade.AppendParagraph(FormatIntroductionTextParagraph(String.Format(meetingLine, meetingNumberWithSuperScript)));
        }

        private Paragraph FormatIntroductionTextParagraph(string agendaIntroductionLine)
        {

            //Have to create whole paragraph here as the run properties needed to be created here
            Paragraph paragraph = new Paragraph();
            Run paragraphRun = new Run();
            Text runText = new Text(agendaIntroductionLine);
            paragraphRun.AppendChild<Text>(runText);
            paragraph.AppendChild<Run>(paragraphRun);
            RunProperties b = new RunProperties();
            //center justification, arial 14 font size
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
