using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Status for an <see cref="BaseActionItem"/>.
    /// </summary>
    public enum ActionItemStatus
    {
        /// <summary>
        /// <see cref="BaseActionItem"/> that has not been discussed.
        /// </summary>
        NotDiscussed = 1,

        /// <summary>
        /// <see cref="BaseActionItem"/> that has been discussed.
        /// </summary>
        Discussed = 2,

        /// <summary>
        /// <see cref="BaseActionItem"/> that is to be revisited.
        /// </summary>
        ToBeRevisited = 3
    }
}