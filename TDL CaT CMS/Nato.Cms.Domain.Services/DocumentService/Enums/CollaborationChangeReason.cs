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
        /// Request to stop the <see cref="DocumentCollaboration"/> due to time expired.
        /// </summary>
        [Display(Name = "Time Expired")]
        TimeExpired = 1,

        /// <summary>
        /// Request to stop the <see cref="DocumentCollaboration"/> by the originator.
        /// </summary>
        [Display(Name = "Originator Stopped Collaboration")]
        OriginatorStoppedCollaboration = 2,

        /// <summary>
        /// Request to create a new <see cref="DocumentCollaboration"/>.
        /// </summary>
        [Display(Name = "New Collaboration")]
        NewCollaboration = 3,

        /// <summary>
        /// Request to end <see cref="DocumentCollaboration"/>s.
        /// </summary>
        [Display(Name = "The originator wishes to end collaboration")]
        OriginatorWantsToStopCollaboration = 4,

        /// <summary>
        /// Request to add new <see cref="Collaborator"/>s.
        /// </summary>
        [Display(Name = "Originator Added Collaborators")]
        NewCollaborators = 5,

        /// <summary>
        /// Request to extend a <see cref="DocumentCollaboration"/>.
        /// </summary>
        [Display(Name = "Collaboration Extended by System")]
        CollaborationExtended = 6
    }
}
