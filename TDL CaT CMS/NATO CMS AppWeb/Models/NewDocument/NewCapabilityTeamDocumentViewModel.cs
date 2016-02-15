using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.NewDocument
{

    /// <summary>
    /// View model used in the generation of new capability team documents
    /// </summary>
    public class NewCapabilityTeamDocumentViewModel : NewDocumentViewModel
    {
        /// <summary>
        /// The display name of the group.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// The ID number of the group.
        /// </summary>
        [Required]
        public int GroupId { get; set; }

    }
}