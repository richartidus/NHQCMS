using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Interface for models representing an <see cref="BaseActionItem"/> in a report.
    /// </summary>
    public interface IActionItemPreviewModel
    {
        /// <summary>
        /// Gets the description for the item.
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Gets the formatted number for the item.
        /// </summary>
        string FormattedNumber { get; }

        /// <summary>
        /// Gets the actionees for the item.
        /// </summary>
        string Actionees { get; }

        /// <summary>
        /// Gets the deadline for the item.
        /// </summary>
        string Deadline { get; }
    }
}
