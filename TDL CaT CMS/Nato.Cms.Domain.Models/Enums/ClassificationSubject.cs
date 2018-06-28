using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Enum for the context of the chosen <see cref="Classification"/>.
    /// </summary>
    public enum ClassificationSubject
    {
        /// <summary>
        /// For when the context of the <see cref="Classification"/> being chosen is for a <see cref="Document"/>.
        /// </summary>
        Document = 0,

        /// <summary>
        /// For when the context of the <see cref="Classification"/> being chosen is for a <see cref="Meeting"/>.
        /// </summary>
        Meeting = 1,

        /// <summary>
        /// For when the context of the <see cref="Classification"/> being chosen is for a <see cref="BaseAction"/>.
        /// </summary>
        Action = 2,

        /// <summary>
        /// For when the context of the <see cref="Classification"/> being chosen is for a <see cref="Presentation"/>.
        /// </summary>
        Presentation = 3
    }
}
