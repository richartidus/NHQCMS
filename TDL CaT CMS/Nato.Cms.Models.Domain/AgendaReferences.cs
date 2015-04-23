using Nato.Cms.Models.Domain.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;

namespace Nato.Cms.Models.Domain
{

    /// <summary>
    /// Model for the References in the Meeting Management Module.
    /// </summary>
    public class AgendaReferences : DataStoreEntityBase, IAgendaModel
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
        [ForeignKey("Document")]
        public int DocumentId { get; set; }

        /// <summary>
        /// Object Link for <see cref="AgendaItemId"/>.
        /// </summary>
        public virtual AgendaItem AgendaItem { get; set; }

        /// <summary>
        /// Object Link for <see cref="DocumentId"/>.
        /// </summary>
        public virtual Revision Document { get; set; }
       
    }
}