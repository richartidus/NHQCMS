using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used for resetting passwords.
    /// </summary>
    public class ResetPasswordViewModel
    {
        /// <summary>
        /// Gets or sets the password reset token the user received via email.
        /// </summary>
        [Required]
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the new password the user is requesting to use.
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        [DisplayName("New Password")]
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets confirmation of the <see cref="NewPassword"/>.
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        [DisplayName("Confirm New Password")]
        [Compare(
            "NewPassword",
            ErrorMessage = "The New Password and Confirm New Password fields do not match.")]
        public string ConfirmNewPassword { get; set; }
    }
}