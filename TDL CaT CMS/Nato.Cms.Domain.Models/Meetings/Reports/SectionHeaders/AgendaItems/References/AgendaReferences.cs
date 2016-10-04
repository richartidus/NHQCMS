using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.MeetingManagement;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Model for the References in the Meeting Management Module.
    /// </summary>
    public class AgendaReferences
        : BoldItem,
            IAgendaModel
    {
        /// <summary>
        /// An Agenda Reference belongs to a section header.
        /// </summary>
        [ForeignKey("AgendaItem")]
        public int AgendaItemId { get; set; }

        /// <summary>
        /// The Id of the document that we want to reference.
        /// </summary>
        [ForeignKey("Revision")]
        public int RevisionId { get; set; }

        /// <summary>
        /// Object Link for <see cref="AgendaItemId"/>.
        /// </summary>
        public virtual AgendaItem AgendaItem { get; set; }

        /// <summary>
        /// Object Link for <see cref="RevisionId"/>.
        /// </summary>
        public virtual Revision Revision { get; set; }

        /// <summary>
        /// Order that the item should appear on the view.
        /// </summary>
        public int Position { get; set; }
    }
}
