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
        /// Gets or sets the ID of the <see cref="DocumentOwner"/> responsible for the new item.
        /// </summary>
        [Required]
        [DisplayName("Custodian")]
        public string Custodian
        {
            get
            {
                if (CustodianId == 0)
                {
                    return string.Empty;
                }
                else
                {
                    return $"{CustodianId.ToString()}";
                }
            }

            set
            {
                string[] parts = (value ?? string.Empty).Split('|');

                int newCustodianId = -1;

                if (parts.Length == 2)
                {
                    if (int.TryParse(parts[0], out newCustodianId))
                    {
                        CustodianId = newCustodianId;
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DocumentOwner"/> responsible for the new item.
        /// </summary>
        [Required]
        [DisplayName("Document Owner")]
        public string DocumentOwner
        {
            get
            {
                if (DocumentOwnerId == 0)
                {
                    return string.Empty;
                }
                else
                {
                    return $"{DocumentOwnerId.ToString()}";
                }
            }

            set
            {
                string[] parts = (value ?? string.Empty).Split('|');

                int newDocumentOwnerId = -1;

                if (parts.Length == 2)
                {
                    if (int.TryParse(parts[0], out newDocumentOwnerId))
                    {
                        DocumentOwnerId = newDocumentOwnerId;
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DocumentOwner"/> responsible for the new item.
        /// </summary>
        public int CustodianId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DocumentOwner"/> responsible for the new item.
        /// </summary>
        public int DocumentOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the list of available document owners to select from.
        /// </summary>
        public SelectList DocumentOwners { get; set; }

        /// <summary>
        /// Gets or sets the list of available custodians to select from.
        /// </summary>
        public SelectList Custodians { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a sponsored item.
        /// </summary>
        [Required]
        public bool Sponsored { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can update
        /// </summary>
        public bool CanUpdate { get; set; }
    }
}
