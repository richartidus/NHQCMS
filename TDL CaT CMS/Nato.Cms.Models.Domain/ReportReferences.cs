using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Object representation of a Reference.
    /// A Reference belongs to an Agenda Item.
    /// </summary>
    public class ReportReferences : DataStoreEntityBase<ReportReferences, int>
    {
        protected ReportReferences() { }

        /// <summary>
        /// Order that the item should appear on the view.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Displays the item as "Striked Through" on the view, and does not carry the item
        /// forward into the next Meeting Agenda (the Meeting Report is made from the Meeting Agenda).
        /// </summary>
        public bool IsDeleted { get; set; }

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
        /// The Document Type (working paper etc) foreign key is stored as usually a reference to <see cref="Document"/>
        /// would stores this. <see cref="DocumentType"/> does not store this reference.
        /// </summary>
        [ForeignKey("DocumentType")]
        public int DocumentTypeId { get; set; }

        /// <summary>
        /// Object Link for <see cref="AgendaItemId"/>.
        /// </summary>
        public virtual AgendaItem AgendaItem { get; set; }

        /// <summary>
        /// Object Link for <see cref="DocumentId"/>.
        /// </summary>
        public virtual FileRevision Document { get; set; }

        /// <summary>
        /// Object Link for <see cref="DocumentTypeId"/>
        /// </summary>
        public virtual DocumentType DocumentType { get; set; }
    }
}
