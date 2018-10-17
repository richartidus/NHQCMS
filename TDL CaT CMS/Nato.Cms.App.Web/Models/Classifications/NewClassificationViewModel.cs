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
        [MaxLength(60, ErrorMessage = "Cannot create classification with a name longer than 60 characters")]
        public string Name { get; set; }
    }
}
