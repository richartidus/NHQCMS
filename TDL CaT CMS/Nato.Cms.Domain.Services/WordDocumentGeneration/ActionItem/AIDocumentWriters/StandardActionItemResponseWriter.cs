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
using Nato.Cms.App.Web.Models.Documents.Enums;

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

                        var currentMeeting = unitOfWork.GetRepository<Meeting>().Get(int.Parse(response.Element("MeetingSubmitted").Value));

                        paragraph = CreateParagraph(m_aiReport.Element("ActionList").Attribute("MeetingID").Value == response.Element("MeetingSubmitted").Value, actionItemResponse, currentMeeting);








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


        private Paragraph CreateParagraph(bool referenceWasAddedAtCurrentMeeting, ActionItemResponse actionItemResponse, Meeting currentMeeting)
        {
            var returnValue = default(Paragraph);
            string directory = DetermineDocumentType(actionItemResponse, currentMeeting);




            return returnValue;
        }

        /// <summary>
        /// Figure out the directory for the hyperlink
        /// </summary>
        /// <param name="actionItemResponse"></param>
        /// <returns></returns>
        private string DetermineDocumentType(ActionItemResponse actionItemResponse, Meeting currentMeeting)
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
                if (!actionItemResponse.ItemWasAddedAtMeeting(currentMeeting))
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_OldCommentSheets;
                }
                else
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Dcs;
                }
            }

            if (actionItemResponse.Revision.Document is Paper)
            {
                var paper     = (Paper)actionItemResponse.Revision.Document;
                var paperType = PaperType.Undefined;

                if (Enum.IsDefined(typeof(PaperType), paper.Type.Id))
                {
                    paperType = (PaperType)paper.Type.Id;
                }

                if (paperType == PaperType.WorkingPaper)
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Wps;
                if (paperType == PaperType.InformationPaper)
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Ips;
                if (paperType == PaperType.Presentation)
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Presentations;
                if (paperType == PaperType.Document)
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Documents;
                if (paperType == PaperType.ChangeProposal)
                {
                    var revisions = paper.GetPublishedRevisions();
                    if (revisions.Any())
                    {
                        var noNewRevisionsWereAddedAtCurrentMeeting = !revisions.Select(revision => revision.Meeting.Id == currentMeeting.Id).Any();

                        if (noNewRevisionsWereAddedAtCurrentMeeting)
                        {
                            directory = MeetingZipDirectoryStructure.SubmissionDirectory_DLCPsNoRevisions;
                        }
                    }
                }
            }

            if (directory == string.Empty)
            {
                directory = MeetingZipDirectoryStructure.SubmissionDirectory_Default;
            }

            return directory;
        }
    }
}
