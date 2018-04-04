using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Classifications
{
    /// <summary>
    /// View model for creating new <see cref="Classification"/> entities.
    /// </summary>
    public class NewClassificationViewModel
    {
        /// <summary>
        /// Gets or sets the name of the Classification.
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}
