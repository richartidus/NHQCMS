using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View Model for requesting a password reset.
    /// </summary>
    public class RequestResetPasswordViewModel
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
