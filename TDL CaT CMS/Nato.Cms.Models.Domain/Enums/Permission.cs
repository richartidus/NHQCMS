using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Models.Domain.Enums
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
        /// Change Proposals: Raise/Edit Draft Change Proposals
        /// </summary>
        [Display(Name = "Change Proposals: Raise/Edit Draft Change Proposals")]
        ChangeProposalRaiseEditDraft = 301,

        /// <summary>
        /// Change Proposals: View Draft Change Proposals
        /// </summary>
        [Display(Name = "Change Proposals: View Draft Change Proposals")]
        ChangeProposalViewDraft = 302,

        /// <summary>
        /// Change Proposals: View Published Change Proposals
        /// </summary>
        [Display(Name = "Change Proposals: View Published Change Proposals")]
        ChangeProposalViewPublished = 303,

        /// <summary>
        /// Change Proposals: Delete Own Draft Change Proposals
        /// </summary>
        [Display(Name = "Change Proposals: Delete Own Draft Change Proposals")]
        ChangeProposalDeleteOwnDraft = 304,

        /// <summary>
        /// Change Proposals: Publish/Submit Change Proposals
        /// </summary>
        [Display(Name = "Change Proposals: Publish/Submit Change Proposals")]
        ChangeProposalPublish = 305,

        /// <summary>
        /// Change Proposals: Manage Configuration Items
        /// </summary>
        [Display(Name = "Change Proposals: Manage Configuration Items")]
        ChangeProposalManageConfigurationItems = 306,

        /// <summary>
        /// Change Proposals: Manage Movements
        /// </summary>
        [Display(Name = "Change Proposals: Manage Movements")]
        ChangeProposalManageMovements = 307,

        /// <summary>
        /// Change Proposals: View Published Metadata
        /// </summary>
        [Display(Name = "Change Proposals: View Published Metadata")]
        ChangeProposalViewPublishedMetadata = 308,

        /// <summary>
        /// Change Proposals: View Draft Metadata
        /// </summary>
        [Display(Name = "Change Proposals: View Draft Metadata")]
        ChangeProposalViewDraftMetadata = 309,

        /// <summary>
        /// Change Proposals: New Revision
        /// </summary>
        [Display(Name = "Change Proposals: New Revision")]
        ChangeProposalNewRevision = 310,

        /// <summary>
        /// Change Proposals: Check Out/In Draft
        /// </summary>
        [Display(Name = "Change Proposals: Check Out/In Draft")]
        ChangeProposalCheckOutInDraft = 311,

        /// <summary>
        /// Change Proposals: Request Publish
        /// </summary>
        [Display(Name = "Change Proposals: Request Publish")]
        ChangeProposalRequestPublish = 312,
        #endregion

        #region Change Proposal Comment Sheets
        /// <summary>
        /// Change Proposal Comment Sheets: Generate New Comment Sheets
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Generate New Comment Sheets")]
        ChangeProposalCommentSheetGenerate = 400,

        /// <summary>
        /// Change Proposal Comment Sheets: Publish/Submit Change Proposal Comment Sheets
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Publish/Submit Change Proposal Comment Sheets")]
        ChangeProposalCommentSheetPublish = 401,

        /// <summary>
        /// Change Proposal Comment Sheets: View Change Proposal Comment Sheets
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: View Change Proposal Comment Sheets")]
        ChangeProposalCommentSheetView = 402,

        /// <summary>
        /// Change Proposal Comment Sheets: View Published Metadata
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: View Published Metadata")]
        ChangeProposalCommentSheetViewPublishedMetadata = 403,

        /// <summary>
        /// Change Proposal Comment Sheets: View Draft Metadata
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: View Draft Metadata")]
        ChangeProposalCommentSheetViewDraftMetadata = 404,

        /// <summary>
        /// Change Proposal Comment Sheets: Raise New Revision
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Raise New Revision")]
        ChangeProposalCommentSheetNewRevision = 405,

        /// <summary>
        /// Change Proposal Comment Sheets: Check Out/In Draft
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Check Out/In Draft")]
        ChangeProposalCommentSheetCheckOutInDraft = 406,

        /// <summary>
        /// Change Proposal Comment Sheets: View Drafts
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: View Drafts")]
        ChangeProposalCommentSheetViewDraft = 407,

        /// <summary>
        /// Change Proposal Comment Sheets: View Published Revisions
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: View Published Revisions")]
        ChangeProposalCommentSheetViewPublished = 408,

        /// <summary>
        /// Change Proposal Comment Sheets: Request Publish
        /// </summary>
        [Display(Name = "Change Proposal Comment Sheets: Request Publish")]
        ChangeProposalCommentSheetRequestPublish = 409,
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
        /// Documents: Publish/Submit Documents
        /// </summary>
        [Display(Name = "Documents: Publish/Submit Documents")]
        DocumentsPublishDocuments = 504,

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
        /// Documents: View All Nation's Voting Status
        /// </summary>
        [Display(Name = "Documents: View All Nation's Voting Status")]
        DocumentsViewAllNationsVotingStatus = 508,

        /// <summary>
        /// Documents: View Document Metadata
        /// </summary>
        [Display(Name = "Documents: View Published Metadata")]
        DocumentsViewPublishedMetadata = 509,

        /// <summary>
        /// Documents: View Document Draft Metadata
        /// </summary>
        [Display(Name = "Documents: View Document Draft Metadata")]
        DocumentsViewDraftMetadata = 510,

        /// <summary>
        /// Documents: Raise New Revision
        /// </summary>
        [Display(Name = "Documents: Raise New Revision")]
        DocumentsRaiseNewRevision = 511,

        /// <summary>
        /// Documents: Check Out/In Draft
        /// </summary>
        [Display(Name = "Documents: Check Out/In Draft")]
        DocumentsCheckOutInDraft = 512,

        /// <summary>
        /// Documents: Request Publish
        /// </summary>
        [Display(Name = "Documents: Request Publish")]
        DocumentsRequestPublish = 513,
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
        #endregion

        #region NTDLIP
        /// <summary>
        /// NTDLIP: View/export NTDLIP
        /// </summary>
        [Display(Name = "NTDLIP: View/export NTDLIP")]
        NtdlipViewExport = 700,

        /// <summary>
        /// NTDLIP: Edit national NTDLIP Data
        /// </summary>
        [Display(Name = "NTDLIP: Edit national NTDLIP Data")]
        NtdlipEditNationalData = 701,

        /// <summary>
        /// NTDLIP: List Management
        /// </summary>
        [Display(Name = "NTDLIP: List Management")]
        NtdlipListManagement = 702,
        #endregion

        #region Database Maintenance
        /// <summary>
        /// Database Maintenance: Maintain Lists
        /// </summary>
        [Display(Name = "Database Maintenance: Maintain Lists")]
        DatabaseMaintenanceMaintainLists = 800,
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
        /// Groups: View Group Information
        /// </summary>
        [Display(Name = "Groups: View Group Information")]
        GroupsViewInformation = 1000,

        /// <summary>
        /// Groups: Manage Group
        /// </summary>
        [Display(Name = "Groups: Manage Group")]
        GroupsManage = 1001
        #endregion
    }
}
