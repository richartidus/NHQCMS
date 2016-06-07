using System;
using System.Linq;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    public static class FileLocationHelper
    {
        /// <summary>
        /// Figure out the directory for the hyperlink
        /// </summary>
        /// <param name="actionItemResponse"></param>
        /// <returns></returns>
        public static string DetermineDocumentType(ActionItemResponse actionItemResponse, Meeting currentMeeting)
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
                var paper = (Paper)actionItemResponse.Revision.Document;
                var paperType = PaperType.Undefined;

                if (Enum.IsDefined(typeof(PaperType), paper.Type.Id))
                {
                    paperType = (PaperType)paper.Type.Id;
                }

                if (paperType == PaperType.WorkingPaper)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Wps;
                }

                if (paperType == PaperType.InformationPaper)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Ips;
                }

                if (paperType == PaperType.Presentation)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Presentations;
                }

                if (paperType == PaperType.Document)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectory_Documents;
                }

                if (paperType == PaperType.ChangeProposal)
                {
                    var revisions = paper.GetPublishedRevisions();
                    if (revisions.Any())
                    {
                        var noNewRevisionsWereAddedAtCurrentMeeting =
                            !revisions.Select(revision => revision.Meeting.Id == currentMeeting.Id).Any();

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
