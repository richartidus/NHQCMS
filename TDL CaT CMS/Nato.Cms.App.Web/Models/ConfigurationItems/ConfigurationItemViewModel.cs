using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// View model for viewing details of a <see cref="ConfigurationItem"/>.
    /// </summary>
    public class ConfigurationItemViewModel
    {
        /// <summary>
        /// Gets or sets the <see cref="DataStoreEntityBase.Id"/> of the item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ConfigurationItem.Name"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ConfigurationItem.Abbreviation"/>.
        /// </summary>
        public string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets the name of <see cref="Custodian"/>.
        /// </summary>
        public User Custodian { get; set; }

        /// <summary>
        /// Gets or sets the name of <see cref="ConfigurationItem.DocumentOwner"/>.
        /// </summary>
        [DisplayName("Document Owner")]
        public DocumentOwner DocumentOwner { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a sponsored item.
        /// </summary>
        public bool Sponsored { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can create a new baseline.
        /// </summary>
        public bool CanCreateNewBaselines { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the configuration item contains a proposed baseline edition.
        /// </summary>
        public bool ContainsProposed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can archive
        /// </summary>
        public bool CanArchive { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can archive
        /// </summary>
        public bool CanViewEditions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can update
        /// </summary>
        public bool CanUpdate { get; set; }
    }
}
