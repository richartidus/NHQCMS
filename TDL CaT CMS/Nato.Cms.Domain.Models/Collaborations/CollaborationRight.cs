using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Collaborations
{
    /// <summary>
    /// Rights that a collaborator has on a file
    /// </summary>
    [DefaultValue(Read)]
    public enum CollaborationRight
    {
        [Display(Name = "Read only")]
        Read = 0,

        [Display(Name = "Read/Write")]
        ReadWrite = 1,
    }
}
