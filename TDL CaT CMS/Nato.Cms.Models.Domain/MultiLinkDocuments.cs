using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class MultiLinkDocuments:DataStoreEntityBase<MultiLinkDocuments,int>
    {
        [ForeignKey("ChangeProp")]
        public int ChangeProposalId { get; private set; }

        protected MultiLinkDocuments() { }

        public MultiLinkDocuments(int changePropId, int id = default(int)) : base(id)
        {
            ChangeProposalId = changePropId;
        }

        public virtual ChangeProposal ChangeProp { get; set; }
        public virtual ICollection<DocumentFile> DocFiles { get; set; }
    }
}
