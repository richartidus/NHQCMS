using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for a configuration item
    /// </summary>
    public class ConfigurationItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemViewModel"/> class.
        /// </summary>
        public ConfigurationItemViewModel()
        {
            Editions = new List<ConfigurationItemEditionViewModel>();
        }

        /// <summary>
        /// Database id of the configuration item
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Id of the group that manages this configuration item
        /// </summary>
        [Required]
        public int GroupId { get; set; }

        /// <summary>
        /// Id of the custodian of the configuration item
        /// </summary>
        [Required]
        [DisplayName("Custodian")]
        public int CustodianId { get; set; }

        /// <summary>
        /// Name of the custodian
        /// </summary>
        [DisplayName("Custodian")]
        public string CustodianName { get; set; }

        /// <summary>
        /// Name of the configuration item
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        /// <summary>
        /// Abbreviation of the configuration item
        /// </summary>
        [Required]
        [MaxLength(10)]
        public string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can create new
        /// </summary>
        public bool CanCreateNew { get; set; }

        /// <summary>
        /// Editions of the configuration item
        /// </summary>
        public List<ConfigurationItemEditionViewModel> Editions { get; set; }

        /// <summary>
        /// Indicates if the current user is a super user or NATO support staff
        /// </summary>
        public bool IsCurrentUserSuperUserOrNatoSupportStaff { get; set; }
    }
}
