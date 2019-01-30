using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Represents the status of a <see cref="DocumentCollaboration"/>.
    /// </summary>
    public enum DocumentCollaborationStatus
    {
        /// <summary>
        /// Indicates that the <see cref="DocumentCollaboration"/>  is open.
        /// </summary>
        [Display(Name = "Open")]
        Open,

        /// <summary>
        /// Indicates that the <see cref="DocumentCollaboration"/> is closed.
        /// </summary>
        [Display(Name = "Closed")]
        Closed,

        /// <summary>
        /// Indicates that the <see cref="DocumentCollaboration"/> has expired,
        /// and is awaiting an acknowledgment or extension.
        /// </summary>
        [Display(Name = "Awaiting acknowledgement")]
        AwaitingAcknowledgement,

        /// <summary>
        /// Indicates that the <see cref="DocumentCollaboration"/> is soon due to expire.
        /// </summary>
        [Display(Name = "Due to expire")]
        DueToExpire
    }
}
