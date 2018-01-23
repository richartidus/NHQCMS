using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.RequestAccess
{
    /// <summary>
    /// View model for creating new <see cref="MultinationalOrganisation"/>.
    /// </summary>
    public class RequestMultinationalOrganisationViewModel
    {
        /// <summary>
        /// Gets or sets the name for the new <see cref="MultinationalOrganisation"/>.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email address to contact once the new <see cref="MultinationalOrganisation"/> has been created.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
