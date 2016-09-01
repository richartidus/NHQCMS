using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Validators;
using Nato.Cms.Domain.Models;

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
        [DataType(DataType.Password)]
        [DisplayName("New Password")]
        [NewPassword]
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets confirmation of the <see cref="NewPassword"/>.
        /// </summary>
        [DataType(DataType.Password)]
        [DisplayName("Confirm New Password")]
        [Compare(nameof(NewPassword), ErrorMessage = "The New Password and Confirm New Password fields do not match.")]
        public string ConfirmNewPassword { get; set; }
    }
}