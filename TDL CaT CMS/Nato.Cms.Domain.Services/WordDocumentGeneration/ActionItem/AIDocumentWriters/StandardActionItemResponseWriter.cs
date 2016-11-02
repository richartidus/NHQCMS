using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters
{
    internal class StandardActionItemResponseWriter : IActionItemResponseWriter
    {
        private const string m_refStyleId = "standardAiResponse";

        private const string m_newRefStyleId = "newStandardAiResponse";

        private readonly XDocument m_aiReport;

        private User m_currentUser;

        private WordprocessingDocumentFacade m_wordDocument;

        public StandardActionItemResponseWriter(XDocument aiReport)
        {
            m_aiReport = aiReport;
        }

        public Style ResponseStyle()
        {
            return new Style(
                new ParagraphProperties()
                {
                    SpacingBetweenLines = new SpacingBetweenLines()
                    {
                        Before = "0",
                        After = "0"
                    }
                },
                new RunProperties()
                {
                    Bold = new Bold() { Val = false }
                })
                  {
                     StyleId = m_refStyleId
                  };
        }

        public Style NewResponseStyle()
        {
            return new Style(
                new ParagraphProperties()
                {
                    SpacingBetweenLines = new SpacingBetweenLines()
                    {
                        Before = "0",
                        After = "0"
                    }
                },
                new RunProperties()
                {
                    Bold = new Bold() { Val = true }
                })
                  {
                     StyleId = m_newRefStyleId
                  };
        }

        public List<Paragraph> WriteParagraph(
            IEnumerable<XElement> responses,
            UnitOfWork unitOfWork,
            WordprocessingDocumentFacade wordDocument,
            User currentUser,
            bool withLinks = false)
        {
            m_wordDocument = wordDocument;
            m_currentUser = currentUser;

            var result = new List<Paragraph>();

            if (responses.Any())
            {
                responses.ToList()
                    .ForEach(
                        response =>
                        {
                            var paragraph = default(Paragraph);

                            int responseId = int.Parse(response.Element("Id").Value);
                            var actionItemResponse = unitOfWork.GetRepository<ActionItemResponse>().Get(responseId);

                            var groupsMeeting =
                                unitOfWork.GetRepository<Meeting>()
                                    .Get(int.Parse(response.Element("MeetingSubmitted").Value));

                            var currentMeeting = unitOfWork.GetRepository<Meeting>()
                                .Get(meeting => meeting.Group.Id == groupsMeeting.Group.Id)
                                .Where(m => m.Status == MeetingStatus.Open)
                                .FirstOrDefault();

                            paragraph = CreateParagraph(actionItemResponse, currentMeeting, withLinks);

                            result.Add(paragraph);
                        });
            }
            else
            {
                // TableCells are considered corrupt unless if they don't contain a paragraph. if no comment sheets were present then add a blank paragraph
                result.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
            }

            return result;
        }

        private Paragraph CreateParagraph(ActionItemResponse actionItemResponse, Meeting currentMeeting, bool withLinks)
        {
            var returnValue = default(Paragraph);

            // Determine the reference folder for the response.
            var referenceResponseLocation = MeetingZipDirectoryStructure.ReferenceDirectory;
            var recordActionItem = actionItemResponse.ActionItem as RecordActionItem;
            if (recordActionItem != null)
            {
                referenceResponseLocation = $@"{referenceResponseLocation}/{recordActionItem.RecordAgendaItem.RecordSectionHeader.Position}_{recordActionItem.RecordAgendaItem.Position} {recordActionItem.RecordAgendaItem.Name}";
            }
            else
            {
                var agendaActionItem = actionItemResponse.ActionItem as AgendaActionItem;
                referenceResponseLocation = $@"{referenceResponseLocation}/{agendaActionItem.AgendaAgendaItem.AgendaSectionHeader.Position}_{agendaActionItem.AgendaAgendaItem.Position} {agendaActionItem.AgendaAgendaItem.Name}";
            }

            var fileLocationRelativeToDocument = string.Format(
                @"../../{0}/{1}",
                referenceResponseLocation,
                actionItemResponse.Revision.PublishedFile.FullFileName);
            var fileUri = new Uri(
                string.Format("{0}#{1}", fileLocationRelativeToDocument, actionItemResponse.Id),
                UriKind.RelativeOrAbsolute);
            var hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(
                fileUri,
                true,
                "rr" + actionItemResponse.Id.ToString());

            var text = new Text(actionItemResponse.Revision.DocumentNumberForRevision);
            var run = new Run();
            var runProperties = new RunProperties();
            var colour = new Color { Val = "242990" };
            var bold = new Bold();

            if (actionItemResponse.Meeting.Id == currentMeeting.Id)
            {
                runProperties.Append(bold);
            }

            if (withLinks)
            {
                runProperties.Append(colour);
            }

            runProperties.Append(text);
            run.Append(runProperties);

            if (withLinks)
            {
                var referenceLink = new Hyperlink(run)
                {
                    Id = hlRelationship.Id
                };

                returnValue = new Paragraph(referenceLink);
            }
            else
            {
                returnValue = new Paragraph(run);
            }

            return returnValue;
        }
    }
}
