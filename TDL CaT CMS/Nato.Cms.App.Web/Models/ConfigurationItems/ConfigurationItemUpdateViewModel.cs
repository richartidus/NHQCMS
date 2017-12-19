using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// View model for updating an existing <see cref="ConfigurationItem"/>.
    /// </summary>
    public class ConfigurationItemUpdateViewModel
    {
        /// <summary>
        /// Gets or sets <see cref="DataStoreEntityBase.Id"/>.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ConfigurationItem.Name"/>.
        /// </summary>
        [Required]
        [MaxLength(ConfigurationItem.NameMaxLength)]
        [RegularExpression(ConfigurationItem.NameRegex, ErrorMessage = "The field {0} can only contain letters, numbers, spaces and ().-/")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ConfigurationItem.Abbreviation"/>.
        /// </summary>
        [Required]
        [MaxLength(ConfigurationItem.AbbreviationMaxLength)]
        [RegularExpression(ConfigurationItem.AbbreviationRegex, ErrorMessage = "The field {0} can only contain letters, numbers and -")]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Group"/> to associate the new item with.
        /// </summary>
        [Required]
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DocumentOwner"/> responsible for the item.
        /// </summary>
        [Required]
        [DisplayName("Custodian")]
        public int CustodianId { get; set; }

        /// <summary>
        /// Gets or sets the list of available custodians to select from.
        /// </summary>
        public SelectList Custodians { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a sponsored item.
        /// </summary>
        [Required]
        public bool Sponsored { get; set; }
    }
}
