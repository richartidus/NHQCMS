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
        /// The minimum length of the password.
        /// </summary>
        private const int MinLength = 8;

        /// <summary>
        /// The message to be displayed upon length validation not being met.
        /// </summary>
        private const string MinLengthMessage = "Password must be greater than '8' characters.";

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
        [MinLengthIgnoreWhitespace(MinLength, ErrorMessage = MinLengthMessage)]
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
        [MinLength(MinLength, ErrorMessage = MinLengthMessage)]
        public string ConfirmNewPassword { get; set; }
    }
}