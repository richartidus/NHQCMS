using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class MultiLinkDocuments:DataStoreEntityBase<MultiLinkDocuments,int>
    {
        [ForeignKey("ChangeProp")]
        public int ChangeProposalId { get; private set; }

        [Column("MlNumberId",Order = 0)]
        public int MlNumberId { get; private set; }

        protected MultiLinkDocuments() { }

        public MultiLinkDocuments(int changePropId,int mlNumber, int id = default(int)) : base(id)
        {
            ChangeProposalId = changePropId;
            MlNumberId = mlNumber;
        }

        public virtual ChangeProposal ChangeProp { get; set; }
    }
}
