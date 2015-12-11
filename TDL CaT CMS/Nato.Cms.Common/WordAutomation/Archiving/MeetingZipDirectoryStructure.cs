using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common.WordAutomation.Archiving
{
    /// <summary>
    /// Static class containing direcory names for the meeting zip folder
    /// </summary>
    public static class MeetingZipDirectoryStructure
    {

        //Zip file root directory
        public const string AdministrationDirectory = "0 Administration";
        public const string AgendaDirectory = "1 Agenda";
        public const string ReferenceDirectory = "2 References";
        public const string SubmissionDirectory = "3 Submissions";

        //Administration Folder
        public const string AdministrationDirectory_Attendance = MeetingZipDirectoryStructure.AdministrationDirectory + @"\Attendance List";
        public const string AdministrationDirectory_CallingNotice = MeetingZipDirectoryStructure.AdministrationDirectory + @"\Calling Notice";

        //Agenda Directories
        public const string AgendaDirectory_Agenda = MeetingZipDirectoryStructure.AgendaDirectory + @"\01 Agenda";
        public const string AgendaDirectory_Record = MeetingZipDirectoryStructure.AgendaDirectory + @"\02 Record of Meeting";
        public const string AgendaDirectory_ActionItemList = MeetingZipDirectoryStructure.AgendaDirectory + @"\03 Action Item Status List";
        public const string AgendaDirectory_MovementRecord = MeetingZipDirectoryStructure.AgendaDirectory + @"\04 Movement Record";



        //Submission Directories        
        public const string SubmissionDirectory_SlDlcps = MeetingZipDirectoryStructure.SubmissionDirectory + @"\01 Single Link (SL) DLCPs";
        public const string SubmissionDirectory_MLDlcps = MeetingZipDirectoryStructure.SubmissionDirectory + @"\02 Multi Link (ML) DLCPs";
        public const string SubmissionDirectory_Dcs = MeetingZipDirectoryStructure.SubmissionDirectory + @"\03 DLCP Comment Sheets(DCSs)";
        public const string SubmissionDirectory_Wps = MeetingZipDirectoryStructure.SubmissionDirectory + @"\04 Working Papers (WPs)";
        public const string SubmissionDirectory_Ips = MeetingZipDirectoryStructure.SubmissionDirectory + @"\05 Information Papers";
        public const string SubmissionDirectory_Presentations = MeetingZipDirectoryStructure.SubmissionDirectory + @"\06 Presentations";
        public const string SubmissionDirectory_Documents = MeetingZipDirectoryStructure.SubmissionDirectory + @"\07 Documents";
        public const string SubmissionDirectory_DLCPsNoRevisions = MeetingZipDirectoryStructure.SubmissionDirectory + @"\08 DLCPs without new Revisions";
        public const string SubmissionDirectory_OldCommentSheets = MeetingZipDirectoryStructure.SubmissionDirectory + @"\09 Previous Meeting DLCP Comment Sheets (DCSs)";
        public const string SubmissionDirectory_Default = MeetingZipDirectoryStructure.SubmissionDirectory + @"\10 Other";

        //No revisions for DLCPs
        public const string DLCPsNoRevisions_SL = MeetingZipDirectoryStructure.SubmissionDirectory_DLCPsNoRevisions + @"\01 Single Link(SL) DLCPs";
        public const string DLCPsNoRevisions_ML = MeetingZipDirectoryStructure.SubmissionDirectory_DLCPsNoRevisions + @"\02 Multi Link(ML) DLCPs";


    }
}
