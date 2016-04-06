using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters
{
    internal class StandardActionItemResponseWriter : IActionItemResponseWriter
    {
        private const string m_refStyleId = "standardAiResponse";

        private const string m_newRefStyleId = "newStandardAiResponse";

        private readonly XDocument m_aiReport;

        private SystemUser m_currentUser;

        private DocumentSharePointConnector m_sharePoint;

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
            DocumentSharePointConnector sharePoint,
            SystemUser currentUser,
            bool withLinks = false)
        {
            m_wordDocument = wordDocument;
            m_sharePoint = sharePoint;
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

            string directory = FileLocationHelper.DetermineDocumentType(actionItemResponse, currentMeeting);

            var fileLocationRelativeToDocument = string.Format(
                @"../../{0}/{1}",
                directory,
                actionItemResponse.Revision.File.FullFileName);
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

            if (actionItemResponse.ItemWasAddedAtMeeting(currentMeeting))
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
