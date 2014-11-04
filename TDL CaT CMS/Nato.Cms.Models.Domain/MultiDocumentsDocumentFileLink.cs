using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class MultiDocumentsDocumentFileLink : DataStoreEntityBase<MultiDocumentsDocumentFileLink, int>
    {
        [ForeignKey("MultiDoc")]
        public int MultiDocId { get; private set; }

        public int DocFileId { get; private set; }

        protected MultiDocumentsDocumentFileLink()
        {
        }

        public MultiDocumentsDocumentFileLink(int mdId, int dfId, int id = default(int)) : base(id)
        {
            MultiDocId = mdId;
            DocFileId = dfId;
        }

        public virtual MultiLinkDocuments MultiDoc { get; set; }
    }
}
