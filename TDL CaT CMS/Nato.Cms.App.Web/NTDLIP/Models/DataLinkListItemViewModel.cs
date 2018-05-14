using System.ComponentModel;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// The view model for a single <see cref="DataLink"/> in a modal.
    /// </summary>
    public class DataLinkListItemViewModel
    {
        /// <summary>
        /// Gets or sets the Id associated to the <see cref="DataLink"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="DataLink"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the StartYear for the <see cref="DataLinkListItemViewModel"/>.
        /// </summary>
        [DisplayName("Start Year")]
        public int StartYear { get; set; }

        /// <summary>
        /// Gets or sets the EndYear for the <see cref="DataLinkListItemViewModel"/>.
        /// </summary>
        [DisplayName("End Year")]
        public int EndYear { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationPriority"/> of a <see cref="DataLinkListItemViewModel"/>.
        /// </summary>
        public string Priority { get; set; }
    }
}