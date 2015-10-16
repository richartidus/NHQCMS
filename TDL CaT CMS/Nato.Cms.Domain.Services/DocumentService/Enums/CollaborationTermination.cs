using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// Contains reasons for Document Collaboration termination
    /// </summary>
    public enum CollaborationTermination
    {
        [Display(Name = "Time Expired")]
        TimeExpired
    }
}
