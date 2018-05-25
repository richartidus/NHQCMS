using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// The view model for a single <see cref="DataLink"/> in a modal.
    /// </summary>
    public class DataLinkImplementationListItemViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Platform"/>.
        /// </summary>
        public int? PlatformId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="DataLink"/> itself.
        /// </summary>
        [Required]
        [DisplayName("Data Link")]
        public int? DataLinkId { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="DataLink"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the StartYear for the <see cref="DataLinkImplementationListItemViewModel"/>.
        /// </summary>
        [Required]
        [DisplayName("Start Year")]
        [Range(1900, 9999, ErrorMessage = "Start year must be between 1900 and 9999")]
        public int? StartYear { get; set; }

        /// <summary>
        /// Gets or sets the EndYear for the <see cref="DataLinkImplementationListItemViewModel"/>.
        /// </summary>
        [Required]
        [DisplayName("End Year")]
        [Range(1900, 9999, ErrorMessage = "End year must be between 1900 and 9999")]
        public int? EndYear { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationPriority"/> of a <see cref="DataLink"/>.
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the Id of a <see cref="DataLinkImplementationPriority"/>.
        /// </summary>
        [Required]
        [DisplayName("Priority")]
        public int? PriorityId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLink"/>s for the <see cref="DataLinkImplementationListItemViewModel"/>.
        /// </summary>
        public SelectList DataLinks { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationPriority"/> for the <see cref="DataLinkImplementationListItemViewModel"/>.
        /// </summary>
        public SelectList Priorities { get; set; }
    }
}