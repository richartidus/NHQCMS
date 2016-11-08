using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoOrganisations;

namespace Nato.Cms.App.Web.Models.NatoAgencies
{
    /// <summary>
    /// View model for the NATO agency object
    /// </summary>
    public class NatoAgencyViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the view model.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the view model.
        /// </summary>
        [Required]
        [MaxLength(NatoAgency.NameMaxLength)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="NatoBody"/> associated with the <see cref="NatoAgency"/>.
        /// </summary>
        [Required]
        [DisplayName("Senior Body")]
        public int SeniorBodyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="NatoBody"/> associated with the <see cref="NatoAgency"/>.
        /// </summary>
        [DisplayName("Senior Body")]
        public string SeniorBodyName { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="NatoBody"/> entities.
        /// </summary>
        public SelectList NatoBodies { get; set; }
    }
}
