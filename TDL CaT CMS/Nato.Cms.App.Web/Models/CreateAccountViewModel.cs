using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Validators;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for creating a new account.
    /// </summary>
    public class CreateAccountViewModel
    {
        /// <summary>
        /// Gets or sets the creation token for the account creation.
        /// </summary>
        [Required]
        public string CreationToken { get; set; }

        /// <summary>
        /// Gets or sets the user name that the account is being created for.
        /// </summary>
        [Required]
        [Display(Name = "Username")]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the new password for the account.
        /// </summary>
        [DataType(DataType.Password)]
        [DisplayName("New Password")]
        [NewPassword]
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets the confirm password value for the account.
        /// </summary>
        [DataType(DataType.Password)]
        [DisplayName("Confirm New Password")]
        [Compare(nameof(NewPassword), ErrorMessage = "The New Password and Confirm New Password fields do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
