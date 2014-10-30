using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    public class MovementsViewModel
    {
        [DisplayName("Movement Id")]
        public int MovementId { get; set; }

        [DisplayName("Movement Name")]
        [Required]
        public string MovementName { get; set; }
    }
}