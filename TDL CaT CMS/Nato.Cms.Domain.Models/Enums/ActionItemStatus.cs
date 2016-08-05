using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Status for an <see cref="BaseActionItem"/>.
    /// </summary>
    public enum ActionItemStatus
    {
        /// <summary>
        /// Open <see cref="BaseActionItem"/>.
        /// </summary>
        Open = 1,

        /// <summary>
        /// Closed <see cref="BaseActionItem"/>.
        /// </summary>
        Closed = 2,

        /// <summary>
        /// Discussed <see cref="BaseActionItem"/>.
        /// </summary>
        Discussed = 3
    }
}