using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Validators;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// A view model for the changing of a password for an account.
    /// </summary>
    [Bind(Exclude = "ChangePasswordSuccess")]
    public class ChangePasswordViewModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether the Change Password operation was a success previously.
        /// </summary>
        public bool ChangePasswordSuccess { get; set; }

        /// <summary>
        /// Gets or sets the current password value for the account.
        /// </summary>
        [DataType(DataType.Password)]
        [DisplayName("Current Password")]
        [CurrentPassword]
        public string CurrentPassword { get; set; }

        /// <summary>
        /// Gets or sets the new password value for the account.
        /// </summary>
        [DataType(DataType.Password)]
        [DisplayName("New Password")]
        [NewPassword]
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets the confirm password value for the account.
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        [DisplayName("Confirm New Password")]
        [System.ComponentModel.DataAnnotations.Compare(
            nameof(NewPassword),
            ErrorMessage = "The New Password and Confirm New Password fields do not match.")]
        public string ConfirmNewPassword { get; set; }
    }
}
