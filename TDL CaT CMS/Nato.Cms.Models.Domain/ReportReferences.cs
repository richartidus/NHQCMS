using System.Collections.Generic;
namespace Nato.Cms.Models.Domain
{
    public class ReportReferences : DataStoreEntityBase<ReportReferences, int>
    {
        protected ReportReferences() { }

        public int Order { get; set; }
        public bool IsDeleted { get; set; }

        public int DocumentId { get; set; }
        public virtual Document Document {get; set;}
    }
}
