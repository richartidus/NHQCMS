using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class MultiDocumentsDocumentFileLink : DataStoreEntityBase<MultiDocumentsDocumentFileLink, int>
    {
        public int MlNumberId { get; private set; }

        public int DocFileId { get; private set; }

        protected MultiDocumentsDocumentFileLink()
        {
        }

        public MultiDocumentsDocumentFileLink(int mdNumberId, int dfId, int id = default(int)) : base(id)
        {
            MlNumberId = mdNumberId;
            DocFileId = dfId;
        }
    }
}
