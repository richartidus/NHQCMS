using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a single pending account for action.
    /// </summary>
    public class PendingAccountActionViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the account the action is being performed on.
        /// </summary>
        [Required]
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the role selected by the HoD or group manager for the pending account to have.
        /// </summary>
        [Required]
        [Display(Name = "Role")]
        public AccountRole ActualRole { get; set; }

        /// <summary>
        /// Gets or sets the action to perform on the account.
        /// </summary>
        [Required]
        [Display(Name = "Action")]
        public AccountApprovalActionType Action { get; set; }
    }
}
