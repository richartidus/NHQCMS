using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Filters;

namespace Nato.Cms.App.Web.Models
{
    public class CreateAccountViewModel
    {
        [Required]
        public string CreationToken { get; set; }

        [Required]
        [Display(Name = "Username")]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        [MinLengthIgnoreWhitespace(8, ErrorMessage = "The new password must have a minimum length of '8'.")]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        [MinLengthIgnoreWhitespace(8)]
        public string ConfirmPassword { get; set; }
    }
}
