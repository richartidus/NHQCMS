using System;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    /// <summary>
    /// Helper for determine file locations.
    /// </summary>
    public static class FileLocationHelper
    {
        /// <summary>
        /// Determines a <see cref="Revision"/> submission folder.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to lookup.</param>
        /// <returns>The determined <see cref="Revision"/> submission folder.</returns>
        public static string DetermineSubmissionFolder(Revision revision)
        {
            var directory = MeetingZipDirectoryStructure.SubmissionDirectoryOther;

            // Is it a Change Proposal document?
            if (revision.Document is ChangeProposal)
            {
                var changeProposal = (ChangeProposal) revision.Document;
                if (changeProposal.IsMultiDocumentChangeProposal)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectoryMultiLinkChangeProposals;
                }
                else
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectorySingleLinkChangeProposals;
                }
            }

            // Is it a Comment Sheet document?
            else if (revision.Document is CommentSheet)
            {
                directory = MeetingZipDirectoryStructure.SubmissionDirectoryChangeProposalCommentSheets;
            }

            // Is it a Paper document?
            else if (revision.Document is Paper)
            {
                var paper = (Paper) revision.Document;

                // Determine the paper type.
                var paperType = PaperType.Undefined;
                if (Enum.IsDefined(typeof(PaperType), paper.Type.Id))
                {
                    paperType = (PaperType)paper.Type.Id;
                }

                if (paperType == PaperType.WorkingPaper)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectoryWorkingPapers;
                }

                if (paperType == PaperType.InformationPaper)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectoryInformationPapers;
                }

                if (paperType == PaperType.Presentation)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectoryPresentations;
                }

                if (paperType == PaperType.GeneralDocument)
                {
                    directory = MeetingZipDirectoryStructure.SubmissionDirectoryDocuments;
                }
            }

            return directory;
        }
    }
}
