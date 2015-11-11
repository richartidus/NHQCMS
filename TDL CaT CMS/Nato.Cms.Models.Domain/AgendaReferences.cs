using Nato.Cms.Models.Domain.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using Nato.Cms.Models.Domain.MeetingManagement;

namespace Nato.Cms.Models.Domain
{

    /// <summary>
    /// Model for the References in the Meeting Management Module.
    /// </summary>
    public class AgendaReferences : BoldItem, IAgendaModel
    {
        /// <summary>
        /// Order that the item should appear on the view.
        /// </summary>
        public int Position { get; set; }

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
        public virtual CapabilityTeamDocumentRevision Revision { get; set; }
       
    }
}