using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// Contains reasons for Document Collaboration termination
    /// 0 is reserved for default
    /// </summary>
    public enum CollaborationChangeReason
    {
        [Display(Name = "Time Expired")]
        TimeExpired = 1, 

        [Display(Name = "Originator Stopped Collaboration")]
        OriginatorStoppedCollaboration = 2, 

        [Display(Name = "New Collaboration")]
        NewCollaboration = 3, 

        [Display(Name = "The originator wishes to end collaboration")]
        OriginatorWantsToStopCollaboration = 4
    }
}
