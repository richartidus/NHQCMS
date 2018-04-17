using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// Contains reasons for <see cref="DocumentCollaboration"/> termination.
    /// </summary>
    public enum CollaborationChangeReason
    {
        /// <summary>
        /// Time expired.
        /// </summary>
        [Display(Name = "Time Expired")]
        TimeExpired = 1,

        /// <summary>
        /// Stopped by originator.
        /// </summary>
        [Display(Name = "Originator Stopped Collaboration")]
        OriginatorStoppedCollaboration = 2,

        /// <summary>
        /// New collaboartion.
        /// </summary>
        [Display(Name = "New Collaboration")]
        NewCollaboration = 3,

        /// <summary>
        /// Request to end collaboartion.
        /// </summary>
        [Display(Name = "The originator wishes to end collaboration")]
        OriginatorWantsToStopCollaboration = 4,

        /// <summary>
        /// Request to add new collaborations.
        /// </summary>
        [Display(Name = "Originator Added Collaborators")]
        NewCollaborators = 5
    }
}
