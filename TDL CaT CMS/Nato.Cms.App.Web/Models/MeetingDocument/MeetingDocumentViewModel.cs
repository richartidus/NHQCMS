using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocument
{
    /// <summary>
    /// View-model for MeetingDocument views.
    /// </summary>
    public class MeetingDocumentViewModel
    {
        /// <summary>
        /// Gets or sets selected <see cref="Meeting"/> identifer.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets selected <see cref="Meeting"/>.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets available <see cref="Meeting"/>s to choose from.
        /// </summary>
        public SelectList AvailableMeetings { get; set; }
    }
}
