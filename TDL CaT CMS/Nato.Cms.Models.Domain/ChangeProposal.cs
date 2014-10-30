using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class ChangeProposal : DataStoreEntityBase<ChangeProposal, int>
    {
        [ForeignKey("DocFile")]
        public int DocFileId { get; private set; }

        protected ChangeProposal() { }

        public ChangeProposal(int docFileId, int id = default (int)) : base(id)
        {
            DocFileId = docFileId;
        }

        public virtual DocumentFile DocFile { get; set; }
    }
}
