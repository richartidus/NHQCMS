using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Interface for models representing an <see cref="BaseActionItem"/> in a report.
    /// </summary>
    public interface IActionItemPreviewModel
    {
        /// <summary>
        /// Gets the formatted number for the item.
        /// </summary>
        string FormattedNumber { get; }

        /// <summary>
        /// Gets the initial description for the item.
        /// </summary>
        string InitialDescription { get; }

        /// <summary>
        /// Gets the actual description for the item.
        /// </summary>
        string ActualDescription { get; }

        /// <summary>
        /// Gets the intial actionees for the item.
        /// </summary>
        string InitialActionees { get; }

        /// <summary>
        /// Gets the actual actionees for the item.
        /// </summary>
        string ActualActionees { get; }

        /// <summary>
        /// Gets the self exempt actionees for the item.
        /// </summary>
        string SelfExemptActionees { get; }

        /// <summary>
        /// Gets the initial deadline for the item.
        /// </summary>
        string InitialDeadline { get; }

        /// <summary>
        /// Gets the actual deadline for the item.
        /// </summary>
        string ActualDeadline { get; }
    }
}
