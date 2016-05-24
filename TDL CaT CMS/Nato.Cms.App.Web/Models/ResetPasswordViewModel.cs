using Nato.Cms.App.Web.Filters;
using Nato.Cms.Models.Domain;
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
        /// The message to be displayed upon length validation not being met.
        /// </summary>
        private const string MinLengthMessage = "Password must be greater than '{1}' characters.";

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
        [MinLengthIgnoreWhitespace(User.PasswordMinimumlength, ErrorMessage = MinLengthMessage)]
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