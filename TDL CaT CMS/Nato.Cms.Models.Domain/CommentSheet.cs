using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class CommentSheet : Document
    {
        [ForeignKey("ChangeProp")]
        public int ChangePropId { get; private set; }

        public int CommentSheetNumber { get; private set; }

        protected CommentSheet() { }

        public CommentSheet(int commentSheetNumb,int changePropId,int nationId,int docTypeId, int id = default(int)) : base(docTypeId,nationId,id)
        {
            ChangePropId = changePropId;
            CommentSheetNumber = commentSheetNumb;
        }

        public virtual ChangeProposal ChangeProp { get; set; }
        
    }
}
