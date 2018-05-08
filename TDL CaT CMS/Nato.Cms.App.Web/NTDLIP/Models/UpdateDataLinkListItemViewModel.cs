using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// The view model for a single <see cref="DataLink"/> in a modal.
    /// </summary>
    public class UpdateDataLinkListItemViewModel
    {
        /// <summary>
        /// Gets or sets the Id associated to the <see cref="DataLink"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="DataLink"/>.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the StartYear for the view model.
        /// </summary>
        [Required]
        [DisplayName("Start Year")]
        public int StartYear { get; set; }

        /// <summary>
        /// Gets or sets the EndYear for the view model.
        /// </summary>
        [Required]
        [DisplayName("End Year")]
        public int EndYear { get; set; }

        /// <summary>
        /// Gets or sets the Priority of a <see cref="DataLink"/>.
        /// </summary>
        [Required]
        public string Priority { get; set; }
    }
}