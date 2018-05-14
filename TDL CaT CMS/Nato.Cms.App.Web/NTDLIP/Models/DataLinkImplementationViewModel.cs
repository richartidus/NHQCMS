using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// The view model for <see cref="DataLinkImplementationDetail"/>.
    /// </summary>
    public class DataLinkImplementationViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Reference of the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        public Guid Reference { get; set; }

        /// <summary>
        /// Gets or sets the StartDate for the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        [Required]
        [DisplayName("Start Year")]
        [Range(1900, 9999, ErrorMessage = "Start Year must be between 1900 and 9999")]
        public int StartDate { get; set; }

        /// <summary>
        /// Gets or sets the EndDate for the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        [Required]
        [DisplayName("End Year")]
        [Range(1900, 9999, ErrorMessage = "End Year must be between 1900 and 9999")]
        public int EndDate { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Platform"/>Id for the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        public int PlatformId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationPriority"/>Id for the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        public int PriorityId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLink"/>Id for the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        public int DataLinkId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationPriority"/> for the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationPriority"/>s for the <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        public SelectList Priorities { get; set; }
    }
}
