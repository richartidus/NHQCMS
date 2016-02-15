using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    internal class StandardRecordOfMeetingActionItemWriter : IROMMeetingActionItemWriter
    {
        public StandardRecordOfMeetingActionItemWriter(
            WordprocessingDocumentFacade wordDocument, 
            bool withLinks = false)
        {
            m_WithLinks = withLinks;
            m_wordDocument = wordDocument;
        }

        private bool m_WithLinks { get; set; }

        private WordprocessingDocumentFacade m_wordDocument { get; set; }

        public MeetingActionItem m_meetingActionItem { get; set; }

        public List<Paragraph> WriteParagraph(MeetingActionItem meetingActionItem)
        {
            m_meetingActionItem = meetingActionItem;

            var returnValue = new List<Paragraph>();

            returnValue.Add(
                CreateParagraph(
                    meetingActionItem.Status == "Discussed", 
                    meetingActionItem.ItemWasAddedAtMeeting(
                        meetingActionItem.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id)));

            return returnValue;
        }

        private Paragraph CreateParagraph(bool actionHasBeenDiscussed, bool actionWasAddedAtCurrentMeeting)
        {
            var returnValue = default(Paragraph);

            var fileLocationRelativeToDocument = string.Format(
                @"../../{0}/{1}", 
                MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList, 
                NumberOrdinal.Ordinal(m_meetingActionItem.Meeting.Number) + " " + m_meetingActionItem.Meeting.Group.Name +
                " " + "Meeting Action Item Status List.docx");

            var fileUri = new Uri(
                string.Format("{0}#{1}", fileLocationRelativeToDocument, m_meetingActionItem.Id), 
                UriKind.RelativeOrAbsolute);
            var hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(
                fileUri, 
                true, 
                "ai" + m_meetingActionItem.Id.ToString());

            var text =
                new Text(
                    m_meetingActionItem.Meeting.Group.Name + " Action Item " +
                    m_meetingActionItem.IntroducedAtMeeting.Number + "/" +
                    m_meetingActionItem.ActionItem.ActionItemNumber);
            var run = new Run();
            var runProperties = new RunProperties();
            var colour = new Color { Val = "242990" };
            var bold = new Bold();
            var strike = new Strike();

            if (actionHasBeenDiscussed)
            {
                runProperties.Append(strike);
            }

            if (actionWasAddedAtCurrentMeeting)
            {
                runProperties.Append(bold);
            }

            if (m_WithLinks)
            {
                runProperties.Append(colour);
            }

            runProperties.Append(text);

            run.Append(runProperties);

            var noteTheStatusOf = new Run(
                new Text("Note the status of ") { Space = SpaceProcessingModeValues.Preserve });

            if (m_WithLinks)
            {
                var actionLink = new Hyperlink(run)
                {
                    Id = hlRelationship.Id
                };

                returnValue = new Paragraph(noteTheStatusOf, actionLink);
            }
            else
            {
                returnValue = new Paragraph(noteTheStatusOf, run);
            }

            returnValue.ParagraphProperties = new ParagraphProperties();
            returnValue.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
            {
                Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId
            };

            return returnValue;
        }
    }
}
