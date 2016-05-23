using Nato.Cms.App.Web.Filters;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    [Bind(Exclude = "ChangePasswordSuccess")]
    public class ChangePasswordViewModel
    {
        public bool ChangePasswordSuccess { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [DisplayName("Current Password")]
        public string CurrentPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [DisplayName("New Password")]
        [MinLengthIgnoreWhitespace(8, ErrorMessage = "The new password must have a minimum length of '8'.")]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [DisplayName("Confirm New Password")]
        [System.ComponentModel.DataAnnotations.Compare(
            "NewPassword",
            ErrorMessage = "The New Password and Confirm New Password fields do not match.")]
        public string ConfirmNewPassword { get; set; }
    }
}
