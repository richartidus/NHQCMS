using System.ComponentModel.DataAnnotations;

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
        [MinLength(8)]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        [MinLength(8)]
        public string ConfirmPassword { get; set; }
    }
}
