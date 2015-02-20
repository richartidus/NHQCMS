using Nato.Cms.Models.Domain.ViewModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Object representation of a Reference.
    /// A Reference belongs to an Agenda Item.
    /// </summary>
    public class ReportReference : DataStoreEntityBase<ReportReference, int>
    {
        protected ReportReference() { }

        public ReportReference (int Id = default(int)) : base(Id) { }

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
        /// An Agenda Reference belongs to a agenda item.
        /// </summary>
        [ForeignKey("ReportAgendaItem")]
        public int ReportAgendaItemId { get; set; }

        /// <summary>
        /// The Id of the document that we want to reference.
        /// </summary>
        [ForeignKey("Document")]
        public int DocumentId { get; set; }

        /// <summary>
        /// The DocumentType (working paper etc) is being stored because access to the type is needed,
        /// but this cannot be access through <see cref="Document"/>.
        /// </summary>
        [ForeignKey("DocumentType")]
        public int DocumentTypeId { get; set; }

        /// <summary>
        /// Object Link for <see cref="ReportAgendaItemId"/>.
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

        /// <summary>
        /// Object Link for <see cref="DocumentId"/>.
        /// </summary>
        public virtual FileRevision Document { get; set; }

        /// <summary>
        /// Object Link for <see cref="DocumentTypeId"/>
        /// </summary>
        public virtual DocumentType DocumentType { get; set; }

        /// Methods for modifying a Report Reference ///
        
        public ICollection<ReportReference> CreateReportReferences(IEnumerable<ReportReferencesViewModel> reportReferencesViewModel)
        {
            var reportReferences = new List<ReportReference>();
            foreach (var item in reportReferencesViewModel)
            {
                var reportReference = new ReportReference
                {
                    Order = item.Order,
                    DocumentId = item.DocumentId,
                    DocumentTypeId = item.DocumentTypeId
                };
                reportReferences.Add(reportReference);
            }
            return reportReferences;
        }
    }
}
