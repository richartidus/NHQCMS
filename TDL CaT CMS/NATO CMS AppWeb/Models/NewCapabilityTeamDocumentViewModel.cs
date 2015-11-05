using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{

    /// <summary>
    /// View model used in the generation of new capability team documents
    /// </summary>
    public class NewCapabilityTeamDocumentViewModel : NewDocumentViewModelBase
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