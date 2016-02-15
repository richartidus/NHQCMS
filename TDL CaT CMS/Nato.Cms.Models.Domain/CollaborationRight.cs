using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Models.Domain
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
