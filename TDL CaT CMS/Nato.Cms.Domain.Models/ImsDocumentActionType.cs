using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Action type required for the AC/322 document
    /// </summary>
    public enum ImsDocumentActionType
    {
        None = 0,

        [Display(Name = "Under Silence")]
        UnderSilence = 1,

        [Display(Name = "Comment Period")]
        CommentPeriod = 2,
    }
}
