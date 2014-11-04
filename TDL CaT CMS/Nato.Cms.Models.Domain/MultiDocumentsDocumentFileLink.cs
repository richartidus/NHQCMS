using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class MultiDocumentsDocumentFileLink : DataStoreEntityBase<MultiDocumentsDocumentFileLink, int>
    {
        [ForeignKey("MultiDoc"),Column("MlNumberID",Order = 0)]
        public int MultiDocNumberId { get; private set; }

        public int DocFileId { get; private set; }

        protected MultiDocumentsDocumentFileLink()
        {
        }

        public MultiDocumentsDocumentFileLink(int mdNumberId, int dfId, int id = default(int)) : base(id)
        {
            MultiDocNumberId = mdNumberId;
            DocFileId = dfId;
        }

        public virtual MultiLinkDocuments MultiDoc { get; set; }
    }
}
