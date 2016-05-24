using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.Models.Domain;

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
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        [MinLengthIgnoreWhitespace(User.PasswordMinimumlength, ErrorMessage = "The new password must have a minimum length of '{1}'.")]
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets the confirm password value for the account.
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
