using System;

namespace Nato.Cms.App.Web.Models.Documents.Enums
{
    /// <summary>
    /// Enum of possible buttons to show to manage draft documents.
    /// </summary>
    [Flags]
    public enum DocumentDraftButtons
    {
        /// <summary>
        /// Indicates that no buttons should be shown.
        /// </summary>
        None = 0,

        /// <summary>
        /// Indicates that the Check In button should be shown.
        /// </summary>
        CheckIn = 1,

        /// <summary>
        /// Indicates that the View button should be shown.
        /// </summary>
        View = 2,

        /// <summary>
        /// Indicates that the Check Out button should be shown.
        /// </summary>
        CheckOut = 4,

        /// <summary>
        /// Indicates that the Publish button should be shown.
        /// </summary>
        Publish = 8,

        /// <summary>
        /// Indicates that the Request Publish button should be shown.
        /// </summary>
        RequestPublish = 16,

        /// <summary>
        /// Indicates that the Start Collaboration button should be shown.
        /// </summary>
        StartCollaboration = 32,

        /// <summary>
        /// Indicates that the Reject button should be shown.
        /// </summary>
        Reject = 64,

        /// <summary>
        /// Indicates that the Discard Checkout button should be shown.
        /// </summary>
        DiscardCheckOut = 128,

        /// <summary>
        /// Indicates that the Edit button should be shown.
        /// </summary>
        Edit = 256,

        /// <summary>
        /// Indicates that the Collaboration History button should be shown.
        /// </summary>
        CollaborationHistory = 512,

        /// <summary>
        /// Indicates that the Change Header Logo button should be shown.
        /// </summary>
        ChangeHeaderLogo = 1024,

        /// <summary>
        /// Indicates that the Delete Draft button should be shown.
        /// </summary>
        Delete = 2048,

        /// <summary>
        /// Indicates that the Add Collaborators button should be shown.
        /// </summary>
        AddCollaborators = 4096,

        /// <summary>
        /// Indicates that the Acknowledge/Extend buttons should be shown.
        /// </summary>
        AcknowledgeExtendCollaboration = 8192
    }
}
