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
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Platform"/>.
        /// </summary>
        public int PlatformId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="DataLink"/> itself.
        /// </summary>
        [DisplayName("Data Link")]
        public int? DataLinkId { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="DataLink"/>.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the StartYear for the <see cref="DataLinkImplementationListItemViewModel"/>.
        /// </summary>
        [Required]
        [DisplayName("Start Year")]
        public int StartYear { get; set; }

        /// <summary>
        /// Gets or sets the EndYear for the <see cref="DataLinkImplementationListItemViewModel"/>.
        /// </summary>
        [Required]
        [DisplayName("End Year")]
        public int EndYear { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationPriority"/> of a <see cref="DataLink"/>.
        /// </summary>
        [Required]
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the Id of a <see cref="DataLinkImplementationPriority"/>.
        /// </summary>
        [DisplayName("Priority")]
        public int PriorityId { get; set; }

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