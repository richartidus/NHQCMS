using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    public class ClassificationViewModel
    {
        /// <summary>
        /// The ID of the Classification.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the Classification.
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}
