using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a response to a <see cref="BaseActionItem"/>.
    /// </summary>
    public class ActionItemResponse : DataStoreEntityBase
    {
        /// <summary>
        /// Gets or sets the <see cref="BaseActionItem"/> the response is for.
        /// </summary>
        public virtual BaseActionItem ActionItem { get; set; }

        /// <summary>
        /// Gets or sets the date / time the response was created at.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that created the response.
        /// </summary>
        public virtual User CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Revision"/> that has been provided as the response.
        /// </summary>
        public virtual Revision Revision { get; set; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the response was added at.
        /// </summary>
        public Meeting Meeting => ActionItem.Meeting;
    }
}
