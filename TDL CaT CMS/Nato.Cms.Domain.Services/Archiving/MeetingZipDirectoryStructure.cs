namespace Nato.Cms.Domain.Services.Archiving
{
    /// <summary>
    /// Static class containing directory names for the Meeting zip file.
    /// </summary>
    public static class MeetingZipDirectoryStructure
    {
        /// <summary>
        /// Root - Agenda folder.
        /// </summary>
        public const string AgendaDirectory = "1 Agenda";

        /// <summary>
        /// Agenda - Meeting Agenda.
        /// </summary>
        public const string AgendaDirectoryAgenda = AgendaDirectory + @"\01 Agenda";

        /// <summary>
        /// Agenda - Record of Meeting.
        /// </summary>
        public const string AgendaDirectoryRecordOfMeeting = AgendaDirectory + @"\02 Record of Meeting";

        /// <summary>
        /// Agenda - Action Item Status List.
        /// </summary>
        public const string AgendaDirectoryActionItemStatusList = AgendaDirectory + @"\03 Action Item Status List";

        /// <summary>
        /// Agenda - Movement Record.
        /// </summary>
        public const string AgendaDirectoryMovementRecord = AgendaDirectory + @"\04 Movement Record";

        /// <summary>
        /// Root - Reference folder.
        /// </summary>
        public const string ReferenceDirectory = "2 References";

        /// <summary>
        /// Root - Submissions folder.
        /// </summary>
        public const string SubmissionDirectory = "3 Submissions";

        /// <summary>
        /// Submissions - Single Document Change Proposals.
        /// </summary>
        public const string SubmissionDirectorySingleLinkChangeProposals = SubmissionDirectory + @"\01 Single Document (SD) DLCPs";

        /// <summary>
        /// Submissions - Multi Document Change Proposals.
        /// </summary>
        public const string SubmissionDirectoryMultiLinkChangeProposals = SubmissionDirectory + @"\02 Multi Document (MD) DLCPs";

        /// <summary>
        /// Submissions - Change Proposal Comment Sheets.
        /// </summary>
        public const string SubmissionDirectoryChangeProposalCommentSheets = SubmissionDirectory + @"\03 DLCP Comment Sheets(DCSs)";

        /// <summary>
        /// Submissions - Working Papers.
        /// </summary>
        public const string SubmissionDirectoryWorkingPapers = SubmissionDirectory + @"\04 Working Papers (WPs)";

        /// <summary>
        /// Submissions - Information Papers.
        /// </summary>
        public const string SubmissionDirectoryInformationPapers = SubmissionDirectory + @"\05 Information Papers";

        /// <summary>
        /// Submissions - Presentations.
        /// </summary>
        public const string SubmissionDirectoryPresentations = SubmissionDirectory + @"\06 Presentations";

        /// <summary>
        /// Submissions - Documents.
        /// </summary>
        public const string SubmissionDirectoryDocuments = SubmissionDirectory + @"\07 Documents";

        /// <summary>
        /// Submissions - Change Proposals without new Revisions.
        /// </summary>
        public const string SubmissionDirectoryNoRevisions = SubmissionDirectory + @"\08 DLCPs without new Revisions";

        /// <summary>
        /// Submissions - Change Proposals without new Revisions - Single Document Change Proposals.
        /// </summary>
        public const string SubmissionDirectoryNoRevisionsSingleLink = SubmissionDirectoryNoRevisions + @"\01 Single Document(SD) DLCPs";

        /// <summary>
        /// Submissions - Change Proposals without new Revisions - Multi Document Change Proposals.
        /// </summary>
        public const string SubmissionDirectoryNoRevisionsMultiLink = SubmissionDirectoryNoRevisions + @"\02 Multi Document(MD) DLCPs";

        /// <summary>
        /// Submissions - Previous Meeting Comment Sheets.
        /// </summary>
        public const string SubmissionDirectoryPreviousMeetingCommentSheets = SubmissionDirectory + @"\09 Previous Meeting DLCP Comment Sheets (DCSs)";

        /// <summary>
        /// Submissions - Other documents.
        /// </summary>
        public const string SubmissionDirectoryOther = SubmissionDirectory + @"\10 Other";
    }
}
