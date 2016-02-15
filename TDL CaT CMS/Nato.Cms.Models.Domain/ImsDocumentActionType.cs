using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Action type required for the AC/322 document
    /// </summary>
    public enum ImsDocumentActionType
    {
        None = 0, 

        [Display(Name = "Under Silence")]
        UnderSilence = 1, 

        [Display(Name = "For Comments")]
        ForComments = 2, 
    }
}
