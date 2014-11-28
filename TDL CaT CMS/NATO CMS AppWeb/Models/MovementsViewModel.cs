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

        [DisplayName("Movement Order")]
        [Required]
        public int MovementOrder { get; set; }

        public int[] AlternativeOrders { get; set; }
    }
}