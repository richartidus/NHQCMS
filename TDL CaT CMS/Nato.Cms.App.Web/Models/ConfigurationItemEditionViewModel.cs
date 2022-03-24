using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for displaying configuration item edition information
    /// </summary>
    public class ConfigurationItemEditionViewModel
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckableListTableChangeProposalExtensionViewModel"/> class.
        /// </summary>
        public ConfigurationItemEditionViewModel()
        {
            AssociatedChangeProposals = new List<CheckableListTableChangeProposalExtensionViewModel>();
        }

        /// <summary>
        /// Id of the configuration item
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Id of the configuration item this edition is for
        /// </summary>
        public int ConfigurationItemId { get; set; }

        /// <summary>
        /// Name of the edition
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can associate
        /// </summary>
        public bool CanAssociate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can delete
        /// </summary>
        public bool CanDelete { get; set; }

        /// <summary>
        /// Gets or sets associated Change Proposals of the configuration edition item
        /// </summary>
        public List<CheckableListTableChangeProposalExtensionViewModel> AssociatedChangeProposals { get; set; }
    }
}
