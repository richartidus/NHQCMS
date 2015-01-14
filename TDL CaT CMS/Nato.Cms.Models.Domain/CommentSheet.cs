using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class CommentSheet : Document
    {
        [ForeignKey("ChangeProp")]
        public int ChangePropId { get; private set; }

        public bool Linkable { get; private set; }

        protected CommentSheet() { }

        public CommentSheet(bool linkable,int changePropId,int nationId,int docTypeId, int id = default(int)) : base(docTypeId,nationId,id)
        {
            ChangePropId = changePropId;
            Linkable = linkable;
        }

        public virtual ChangeProposal ChangeProp { get; set; }
        
    }
}
