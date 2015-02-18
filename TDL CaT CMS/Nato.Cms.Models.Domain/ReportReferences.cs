using System.Linq;
using System.Collections.Generic;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Object representation of a Reference.
    /// A Reference belongs to an Agenda Item.
    /// </summary>
    public class ReportReferences : DataStoreEntityBase<ReportReferences, int>
    {
        protected ReportReferences() { }

        public int Order { get; set; }
        public bool IsDeleted { get; set; }
        public int DocumentVersionId { get; set; }
        public virtual IEnumerable<Document> Document {get; set;}

    }
}
