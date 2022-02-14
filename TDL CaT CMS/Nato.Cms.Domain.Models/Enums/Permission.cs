using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// All permissions within the CMS.
    /// </summary>
    public enum Permission
    {
        #region Calendar

        /// <summary>
        /// Calendar: View Calendar
        /// </summary>
        [Display(Name = "Calendar: View Calendar")]
        CalendarView = 100,

        /// <summary>
        /// Calendar: Edit Calendar
        /// </summary>
        [Display(Name = "Calendar: Edit Calendar")]
        CalendarEdit = 101,

        /// <summary>
        /// Calendar: Access and View Calendar Details (Meta data only)
        /// </summary>
        [Display(Name = "Calendar: Access and View Calendar Details (Meta data only)")]
        CalendarAccessViewMetadata = 102,

        #endregion

        #region Submissions

        /// <summary>
        /// Submissions: View Submission Log
        /// </summary>
        [Display(Name = "Submissions: View Submission Log")]
        SubmissionsViewLog = 200,

        #endregion

        #region Change Proposals

        /// <summary>
        /// Change Proposals: Change Proposal Search
        /// </summary>
        [Display(Name = "Change Proposals: Change Proposal Search")]
        ChangeProposalSearch = 300,

        /// <summary>
        /// Change Proposals: View Draft Change Proposals
        /// </summary>
        [Display(Name = "Change Proposals: View Draft Change Proposals")]
        ChangeProposalViewDraft = 301,

        /// <summary>
        /// Change Proposals: View Published Change Proposals
        /// </summary>
        [Display(Name = "Change Proposals: View Published Change Proposals")]
        ChangeProposalViewPublished = 302,

        /// <summary>
        /// Change Proposals: Publish or Reject Change Proposals
        /// </summary>
        [Display(Name = "Change Proposals: Publish or Reject Change Proposals")]
        ChangeProposalPublishReject = 303,

        /// <summary>
        /// Change Proposals: Manage Configuration Items
        /// </summary>
        [Display(Name = "Change Proposals: Manage Configuration Items")]
        ChangeProposalManageConfigurationItems = 304,

        /// <summary>
        /// Change Proposals: Manage Movements
        /// </summary>
        [Display(Name = "Change Proposals: Manage Movements")]
        ChangeProposalManageMovements = 305,

        /// <summary>
        /// Change Proposals: View Metadata
        /// </summary>
        [Display(Name = "Change Proposals: View Metadata")]
        ChangeProposalViewMetadata = 306,

        /// <summary>
        /// Change Proposals: New Revision
        /// </summary>
        [Display(Name = "Change Proposals: New Revision")]
        ChangeProposalNewRevision = 307,

        /// <summary>
        /// Change Proposals: Check Out/In Draft
        /// </summary>
        [Display(Name = "Change Proposals: Check Out/In Draft")]
        ChangeProposalCheckOutInDraft = 308,

        /// <summary>
        /// Change Proposals: Request Publish
        /// </summary>
        [Display(Name = "Change Proposals: Request Publish")]
        ChangeProposalRequestPublish = 309,

        /// <summary>
        /// Change Proposals: Create Change Proposal
        /// </summary>
        [Display(Name = "Change Proposals: Create Change Proposal")]
        ChangeProposalCreate = 310,

        #endregion

        #region Change Proposal Comment Sheets

        /// <summary>
        /// Change Proposal Comment Sheets: Generate New Comment Sheets
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Generate New Comment Sheets")]
        ChangeProposalCommentSheetGenerate = 400,

        /// <summary>
        /// Change Proposal Comment Sheets: Publish or Reject Change Proposal Comment Sheets
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Publish or Reject Change Proposal Comment Sheets")]
        ChangeProposalCommentSheetPublishReject = 401,

        /// <summary>
        /// Change Proposal Comment Sheets: View Metadata
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: View Metadata")]
        ChangeProposalCommentSheetViewMetadata = 402,

        /// <summary>
        /// Change Proposal Comment Sheets: Raise New Revision
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Raise New Revision")]
        ChangeProposalCommentSheetNewRevision = 403,

        /// <summary>
        /// Change Proposal Comment Sheets: Check Out/In Draft
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Check Out/In Draft")]
        ChangeProposalCommentSheetCheckOutInDraft = 404,

        /// <summary>
        /// Change Proposal Comment Sheets: View Drafts
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: View Drafts")]
        ChangeProposalCommentSheetViewDraft = 405,

        /// <summary>
        /// Change Proposal Comment Sheets: View Published Revisions
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: View Published Revisions")]
        ChangeProposalCommentSheetViewPublished = 406,

        /// <summary>
        /// Change Proposal Comment Sheets: Request Publish
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Request Publish")]
        ChangeProposalCommentSheetRequestPublish = 407,

        #endregion

        #region Documents

        /// <summary>
        /// Documents: Document Search
        /// </summary>
        [Display(Name = "Documents: Document Search")]
        DocumentsSearch = 500,

        /// <summary>
        /// Documents: View Draft Documents
        /// </summary>
        [Display(Name = "Documents: View Draft Documents")]
        DocumentsViewDraftDocuments = 501,

        /// <summary>
        /// Documents: View Published Documents
        /// </summary>
        [Display(Name = "Documents: View Published Documents")]
        DocumentsViewPublishedDocuments = 502,

        /// <summary>
        /// Documents: Create/Edit Draft Documents
        /// </summary>
        [Display(Name = "Documents: Create/Edit Draft Documents")]
        DocumentsCreateDraftDocuments = 503,

        /// <summary>
        /// Documents: Publish or Reject Documents
        /// </summary>
        [Display(Name = "Documents: Publish or Reject Documents")]
        DocumentsPublishReject = 504,

        /// <summary>
        /// Documents: View Agenda
        /// </summary>
        [Display(Name = "Documents: View Agenda")]
        DocumentsViewAgenda = 505,

        /// <summary>
        /// Documents: View Change Proposal Movement Record
        /// </summary>
        [Display(Name = "Documents: View Change Proposal Movement Record")]
        DocumentsViewChangeProposalMovementRecord = 506,

        /// <summary>
        /// Documents: View Action Item Status List
        /// </summary>
        [Display(Name = "Documents: View Action Item Status List")]
        DocumentsViewActionItemStatusList = 507,

        /// <summary>
        /// Documents: View Metadata
        /// </summary>
        [Display(Name = "Documents: View Metadata")]
        DocumentsViewMetadata = 508,

        /// <summary>
        /// Documents: Raise New Revision
        /// </summary>
        [Display(Name = "Documents: Raise New Revision")]
        DocumentsRaiseNewRevision = 509,

        /// <summary>
        /// Documents: Check Out/In Draft
        /// </summary>
        [Display(Name = "Documents: Check Out/In Draft")]
        DocumentsCheckOutInDraft = 510,

        /// <summary>
        /// Documents: Request Publish
        /// </summary>
        [Display(Name = "Documents: Request Publish")]
        DocumentsRequestPublish = 511,

        /// <summary>
        /// Documents: Upload Legacy Documents
        /// </summary>
        [Display(Name = "Documents: Upload Legacy Documents")]
        DocumentsUploadLegacyDocuments = 512,

        #endregion

        #region Voting

        /// <summary>
        /// Voting: Manage Voting Periods
        /// </summary>
        [Display(Name = "Voting: Manage Voting Periods")]
        VotingManagePeriods = 600,

        /// <summary>
        /// Voting: Vote on Change Proposals
        /// </summary>
        [Display(Name = "Voting: Vote on Change Proposals")]
        VotingVoteOnChangeProposals = 601,

        /// <summary>
        /// Voting: View Voting Results
        /// </summary>
        [Display(Name = "Voting: View Voting Results")]
        VotingViewResults = 602,

        #endregion

        #region NTDLIP

        /// <summary>
        /// NTDLIP: View/export NTDLIP
        /// </summary>
        [Display(Name = "NTDLIP: View/export NTDLIP")]
        NtdlipViewExport = 700,

        /// <summary>
        /// NTDLIP: Platform Management
        /// </summary>
        [Display(Name = "NTDLIP: Platform Management")]
        NtdlipPlatformManagement = 701,

        /// <summary>
        /// NTDLIP: Data Link Management
        /// </summary>
        [Display(Name = "NTDLIP: Data Link Management")]
        NtdlipDataLinkManagement = 702,

        #endregion

        #region Meetings

        /// <summary>
        /// Meetings: Meeting Management
        /// </summary>
        [Display(Name = "Meetings: Meeting Management")]
        MeetingsManage = 900,

        /// <summary>
        /// Meetings: Respond to Action Items
        /// </summary>
        [Display(Name = "Meetings: Respond to Action Items")]
        MeetingsActionItemResponse = 901,

        #endregion

        #region Groups

        /// <summary>
        /// Groups: Manage Group
        /// </summary>
        [Display(Name = "Groups: Manage Group")]
        GroupsManage = 1000,

        /// <summary>
        /// Groups: Manage Missing Files
        /// </summary>
        [Display(Name = "Groups: Manage Missing Files")]
        GroupsManageMissingFiles = 1001,

        #endregion

        #region

        /// <summary>
        /// DGWM: Create DGWM Document
        /// </summary>
        [Display(Name = "DGWM: Create Document")]
        CreateDgwmDocument = 1100,

        /// <summary>
        /// DGWM: View Published document Metadata
        /// </summary>
        [Display(Name = "DGWM: View Published DGWM Document Metadata")]
        ViewPublishedDgwmDocumentMetadata = 1101,

        /// <summary>
        /// DGWM: Create New DGWM Document Revision
        /// </summary>
        [Display(Name = "DGWM: New DGWM Document Revision")]
        NewDgwmDocumentRevision = 1102,

        /// <summary>
        /// DGWM: Check in/out DGWM Document Draft
        /// </summary>
        [Display(Name = "DGWM: Check out/in draft DGWM document")]
        CheckOutInDgwmDraft = 1103,

        /// <summary>
        /// DGWM: View Draft DGWM Document
        /// </summary>
        [Display(Name = "DGWM: View Draft DGWM Document")]
        ViewDgwmDraft = 1104,

        /// <summary>
        /// DGWM: View Published DGWM Document Revision
        /// </summary>
        [Display(Name = "DGWM: View Published DGWM Document Revision")]
        ViewPublishedDgwmDocumentRevision = 1105,

        #endregion

        #region NATO Working Structures

        /// <summary>
        /// DLSS: Edit Configuration Item
        /// </summary>
        [Display(Name = "DLSS")]
        DLSSCanEditConfigurationItem = 1200,

        /// <summary>
        /// ACO: Edit Configuration Item
        /// </summary>
        [Display(Name = "ACO")]
        ACOCanEditConfigurationItem = 1201,

        /// <summary>
        /// ACT: Edit Configuration Item
        /// </summary>
        [Display(Name = "ACT")]
        ACTCanEditConfigurationItem = 1202,

        /// <summary>
        /// HOD: Edit Configuration Item
        /// </summary>
        [Display(Name = "Head of Delegation")]
        HeadOfDelegation = 2 ,

        /// <summary>
        /// Custodian: Edit Configuration Item
        /// </summary>
        [Display(Name = "Custodian")]
        CustodianCanEditConfigurationItem = 1204,


        #endregion
    }
}
