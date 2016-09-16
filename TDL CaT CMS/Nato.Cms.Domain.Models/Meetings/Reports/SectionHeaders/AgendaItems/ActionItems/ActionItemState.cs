namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Represents the state of an <see cref="BaseActionItem"/>.
    /// </summary>
    public enum ActionItemState
    {
        /// <summary>
        /// Represents an open <see cref="BaseActionItem"/>.
        /// </summary>
        /// <remarks>
        /// Open items will be carried over.
        /// </remarks>
        Open = 1,

        /// <summary>
        /// Represents a closed <see cref="BaseActionItem"/>.
        /// </summary>
        /// <remarks>
        /// Closed items will not be carried over.
        /// </remarks>
        Closed = 2
    }
}
