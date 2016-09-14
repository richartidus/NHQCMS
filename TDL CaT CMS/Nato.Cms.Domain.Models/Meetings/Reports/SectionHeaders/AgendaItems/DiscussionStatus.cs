using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Status for a <see cref="BaseAgendaItemElement{T}"/>.
    /// </summary>
    public enum DiscussionStatus
    {
        /// <summary>
        /// <see cref="BaseAgendaItemElement{T}"/> that has not been discussed.
        /// </summary>
        [Display(Name = "Open")]
        NotDiscussed = 1,

        /// <summary>
        /// <see cref="BaseAgendaItemElement{T}"/> that has been discussed.
        /// </summary>
        [Display(Name = "Closed")]
        Discussed = 2,

        /// <summary>
        /// <see cref="BaseAgendaItemElement{T}"/> that is to be revisited.
        /// </summary>
        [Display(Name = "Revisit")]
        ToBeRevisited = 3
    }
}