using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Status for an <see cref="RecordActionItem"/>.
    /// </summary>
    public enum RecordActionItemStatus
    {
        /// <summary>
        /// <see cref="BaseActionItem"/> that has not been discussed.
        /// </summary>
        [Display(Name = "Open")]
        NotDiscussed = 1,

        /// <summary>
        /// <see cref="BaseActionItem"/> that has been discussed.
        /// </summary>
        [Display(Name = "Closed")]
        Discussed = 2,

        /// <summary>
        /// <see cref="BaseActionItem"/> that is to be revisited.
        /// </summary>
        [Display(Name = "Revisit")]
        ToBeRevisited = 3
    }
}