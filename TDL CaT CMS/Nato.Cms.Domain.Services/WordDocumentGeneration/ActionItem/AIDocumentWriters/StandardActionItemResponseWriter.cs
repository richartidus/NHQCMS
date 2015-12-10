using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Common.WordAutomation.Archiving;
using System;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters
{
    class StandardActionItemResponseWriter : IActionItemResponseWriter
    {
        private const string m_refStyleId = "standardAiResponse";
        private const string m_newRefStyleId = "newStandardAiResponse";

        private readonly XDocument m_aiReport;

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
                }
                ) { StyleId = m_refStyleId };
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
                }
                ) { StyleId = m_newRefStyleId };
        }

        public List<Paragraph> WriteParagraph(IEnumerable<XElement> responses, UnitOfWork unitOfWork)
        {
            var result = new List<Paragraph>();

            if (responses.Any())
            {
                responses.ToList()
                    .ForEach(response =>
                    {
                        var paragraph = default(Paragraph);

                        int responseId = int.Parse(response.Element("Id").Value);
                        var actionItemResponse = unitOfWork.GetRepository<ActionItemResponse>().Get(responseId);

                        paragraph = CreateParagraph(m_aiReport.Element("ActionList").Attribute("MeetingID").Value == response.Element("MeetingSubmitted").Value, actionItemResponse);








                        if (m_aiReport.Element("ActionList").Attribute("MeetingID").Value == response.Element("MeetingSubmitted").Value)
                        {
                            paragraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(response.Element("DocumentName").Value, m_newRefStyleId);
                            paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId() { Val = m_newRefStyleId };
                        }
                        else
                        {
                            paragraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(response.Element("DocumentName").Value, m_refStyleId);
                            paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId() { Val = m_refStyleId };
                        }

                        result.Add(paragraph);
                    });
            }
            else
            {
                //TableCells are considered corrupt unless if they don't contain a paragraph. if no comment sheets were present then add a blank paragraph
                result.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
            }

            return result;
        }


        private Paragraph CreateParagraph(bool referenceWasAddedAtCurrentMeeting, ActionItemResponse actionItemResponse)
        {
            var returnValue = default(Paragraph);

            string directory = DetermineDocumentType(actionItemResponse);

            return returnValue;
        }

        /// <summary>
        /// Figure out the directory for the hyperlink
        /// </summary>
        /// <param name="actionItemResponse"></param>
        /// <returns></returns>
        private string DetermineDocumentType(ActionItemResponse actionItemResponse)
        {
            string directory = string.Empty;

            // Is it a Change Proposal?
            if (actionItemResponse.Revision.Document is ChangeProposal)
            {
                var changeProposal = (ChangeProposal)actionItemResponse.Revision.Document;
                if (changeProposal.IsMultiDocumentChangeProposal)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_MLDlcps;
                }
                else
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_SlDlcps;
                }
            }

            // Is it a Comment Sheet?
            if (actionItemResponse.Revision.Document is CommentSheet)
            {
                directory = MeetingZipDirectoryStructure.SubmissionDirectory_Dcs;
            }

            // Is it a Working Paper?
            if (actionItemResponse.Revision.Document is Paper)
            {
                var paper = (Paper)actionItemResponse.Revision.Document;

                if (paper.Type.Id == PaperIsTypeOf)

                directory = MeetingZipDirectoryStructure.SubmissionDirectory_Wps;
            }

            if (actionItemResponse.Revision.Document is )

            return directory;
        }
    }
}
