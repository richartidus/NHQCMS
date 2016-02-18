using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View Model for reseting passwords.
    /// </summary>
    public class ResetPasswordViewModel
    {
        /// <summary>
        /// Gets or sets the email address of the user who has forgotten their password.
        /// </summary>
        [EmailAddress]
        [MaxLength(255)]
        [Required]
        public string Email { get; set; }
    }
}
