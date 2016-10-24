using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Represents the state of an <see cref="BaseAgendaItemElement{T}"/> within the context of a <see cref="Report"/>.
    /// </summary>
    public enum AgendaItemElementState
    {
        /// <summary>
        /// Represents an open <see cref="BaseAgendaItemElement{T}"/>.
        /// </summary>
        /// <remarks>
        /// Open elements will be carried over to the <see cref="Agenda"/> of the next <see cref="Meeting"/> when the
        /// current one is closed.
        /// </remarks>
        [Display(Name = "Remain")]
        Open = 1,

        /// <summary>
        /// Represents a closed <see cref="BaseAgendaItemElement{T}"/>.
        /// </summary>
        /// <remarks>
        /// Closed elements will not be carried over to the <see cref="Agenda"/> of the next <see cref="Meeting"/> when
        /// the current one is closed.
        /// </remarks>
        [Display(Name = "Delete")]
        Closed = 2
    }
}
