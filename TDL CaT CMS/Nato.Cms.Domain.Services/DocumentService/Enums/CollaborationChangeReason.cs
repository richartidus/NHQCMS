using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// Contains reasons for Document Collaboration termination
    /// </summary>
    public enum CollaborationChangeReason
    {
        [Display(Name = "Time Expired")]
        TimeExpired,

        [Display(Name = "Originator Stopped Collaboration")]
        OriginatorStoppedCollaboration,

        [Display(Name = "New Collaboration")]
        NewCollaboration,

        [Display(Name = "The originator wishes to end collaboration")]
        OriginatorWantsToStopCollaboration
    }
}
