namespace Nato.Cms.Common.WordAutomation.Archiving
{
    /// <summary>
    /// Static class containing direcory names for the meeting zip folder
    /// </summary>
    public static class MeetingZipDirectoryStructure
    {
        // Zip file root directory
        public const string AdministrationDirectory = "0 Administration";

        public const string AgendaDirectory = "1 Agenda";

        public const string ReferenceDirectory = "2 References";

        public const string SubmissionDirectory = "3 Submissions";

        // Administration Folder
        public const string AdministrationDirectory_Attendance = AdministrationDirectory + @"\Attendance List";

        public const string AdministrationDirectory_CallingNotice = AdministrationDirectory + @"\Calling Notice";

        // Agenda Directories
        public const string AgendaDirectory_Agenda = AgendaDirectory + @"\01 Agenda";

        public const string AgendaDirectory_Record = AgendaDirectory + @"\02 Record of Meeting";

        public const string AgendaDirectory_ActionItemList = AgendaDirectory + @"\03 Action Item Status List";

        public const string AgendaDirectory_MovementRecord = AgendaDirectory + @"\04 Movement Record";

        // Submission Directories        
        public const string SubmissionDirectory_SlDlcps = SubmissionDirectory + @"\01 Single Link (SL) DLCPs";

        public const string SubmissionDirectory_MLDlcps = SubmissionDirectory + @"\02 Multi Link (ML) DLCPs";

        public const string SubmissionDirectory_Dcs = SubmissionDirectory + @"\03 DLCP Comment Sheets(DCSs)";

        public const string SubmissionDirectory_Wps = SubmissionDirectory + @"\04 Working Papers (WPs)";

        public const string SubmissionDirectory_Ips = SubmissionDirectory + @"\05 Information Papers";

        public const string SubmissionDirectory_Presentations = SubmissionDirectory + @"\06 Presentations";

        public const string SubmissionDirectory_Documents = SubmissionDirectory + @"\07 Documents";

        public const string SubmissionDirectory_DLCPsNoRevisions =
            SubmissionDirectory + @"\08 DLCPs without new Revisions";

        public const string SubmissionDirectory_OldCommentSheets =
            SubmissionDirectory + @"\09 Previous Meeting DLCP Comment Sheets (DCSs)";

        public const string SubmissionDirectory_Default = SubmissionDirectory + @"\10 Other";

        // No revisions for DLCPs
        public const string DLCPsNoRevisions_SL = SubmissionDirectory_DLCPsNoRevisions + @"\01 Single Link(SL) DLCPs";

        public const string DLCPsNoRevisions_ML = SubmissionDirectory_DLCPsNoRevisions + @"\02 Multi Link(ML) DLCPs";
    }
}
