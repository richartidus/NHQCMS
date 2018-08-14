using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents the status of a document
    /// </summary>
    public enum RevisionStatus : byte
    {
        /// <summary>
        /// Document is a draft and is only visible to the Nation/entity that submitted it
        /// </summary>
        [Display(Name = "Draft")]
        Draft = 0,

        /// <summary>
        /// document is pending acceptance by the HoD
        /// </summary>
        [Display(Name = "Approval Pending")]
        ApprovalPending = 1,

        /// <summary>
        /// The document has been accepted and is visible to the community
        /// </summary>
        [Display(Name = "Approved")]
        Approved = 2,

        /// <summary>
        /// The document has been withdrawn from the community
        /// </summary>
        [Display(Name = "Withdrawn")]
        Withdrawn = 3,

        /// <summary>
        /// The document is under collaboration with other members of the community.
        /// </summary>
        [Display(Name = "Under Collaboration")]
        UnderCollaboration = 4,

        /// <summary>
        /// The document is under review by the DGWM Workflow
        /// </summary>
        [Display(Name = "Under Review")]
        UnderReview = 5,

        /// <summary>
        /// The document is approved but unpublished until the Comment Period / Silence Procedure is closed.
        /// </summary>
        [Display(Name = "Under Comment Period / Silence Procedure")]
        ApprovedForComments = 6,

        /// <summary>
        /// The document is approved and its Comment Period / Silence Procedure has reached its end date / been closed.
        /// </summary>
        [Display(Name = "Awaiting Publishing")]
        AwaitingPublishing = 7
    }
}
