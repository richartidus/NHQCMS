using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// Contains reasons for <see cref="DocumentCollaboration"/> termination.
    /// </summary>
    public enum CollaborationChangeReason
    {
        /// <summary>
        /// Request to stop the <see cref="DocumentCollaboration"/> by the originator.
        /// </summary>
        [Display(Name = "Originator Stopped Collaboration")]
        OriginatorStoppedCollaboration = 1,

        /// <summary>
        /// Request to create a new <see cref="DocumentCollaboration"/>.
        /// </summary>
        [Display(Name = "New Collaboration")]
        NewCollaboration = 2,

        /// <summary>
        /// Request to end <see cref="DocumentCollaboration"/>s.
        /// </summary>
        [Display(Name = "The originator wishes to end collaboration")]
        OriginatorWantsToStopCollaboration = 3,

        /// <summary>
        /// Request to add new <see cref="Collaborator"/>s.
        /// </summary>
        [Display(Name = "Originator Added Collaborators")]
        NewCollaborators = 4,

        /// <summary>
        /// Request to extend a <see cref="DocumentCollaboration"/>.
        /// </summary>
        [Display(Name = "Collaboration Extended by System")]
        CollaborationExtended = 5,

        /// <summary>
        /// Indicates that a <see cref="DocumentCollaboration"/> has expired.
        /// </summary>
        [Display(Name = "Collaboration Due To Expire")]
        CollaborationDueToExpire = 6,

        /// <summary>
        /// Indicates that a <see cref="DocumentCollaboration"/> has been acknowledged for expiration.
        /// </summary>
        CollaborationAcknowledgedToExpire = 7,

        /// <summary>
        /// Indicates that a <see cref="DocumentCollaboration"/> has been permitted to expire.
        /// </summary>
        [Display(Name = "Collaboration Permitted to Expire")]
        CollaborationExpired = 8,

        /// <summary>
        /// Indicates that the document under collaboration has been modified.
        /// </summary>
        [Display(Name = "New check in")]
        NewCheckIn = 9,

        /// <summary>
        /// Indicates that the check out of the document has been discarded.
        /// </summary>
        [Display(Name = "Check out discarded")]
        CheckOutDiscarded = 10
    }
}
