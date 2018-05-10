using System;
using System.ComponentModel;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// View model for the search bar.
    /// </summary>
    public class SearchBarViewModel
    {
        /// <summary>
        /// Gets or sets the Nations for drop down list.
        /// </summary>
        public SelectList Nations { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLink"/>s for drop down list.
        /// </summary>
        public SelectList DataLinks { get; set; }

        /// <summary>
        /// Gets or sets the Id of the selected nation.
        /// </summary>
        [DisplayName("Nation")]
        public int? NationId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="DataLink"/> to use.
        /// </summary>
        [DisplayName("Data Link")]
        public int? DataLinkId { get; set; }

        /// <summary>
        /// Gets or sets the source release from date.
        /// </summary>
        public DateTime? SourceReleaseFrom { get; set; }

        /// <summary>
        /// Gets or sets the source release to date.
        /// </summary>
        public DateTime? SourceReleaseTo { get; set; }

        /// <summary>
        /// Gets or sets the free text search value.
        /// </summary>
        [DisplayName("Text Search")]
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the service date from date, to select only <see cref="DataLink"/>s with a service date
        /// from the year specified.
        /// </summary>
        public int? DataLinkServiceFrom { get; set; }

        /// <summary>
        /// Gets or sets the service date to date, to select only <see cref="DataLink"/>s with a service date less
        /// than the year specified.
        /// </summary>
        public int? DataLinkServiceTo { get; set; }

        /// <summary>
        /// Gets or sets the type of form submit.
        /// </summary>
        public string Submit { get; set; }
    }
}
