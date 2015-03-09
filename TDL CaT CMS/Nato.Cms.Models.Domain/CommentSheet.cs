using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Comment sheet made against a change proposal or multi document group
    /// </summary>
    public class CommentSheet : Document
    {

        /// <summary>
        /// Change proposal this comment sheet is against
        /// </summary>
        public virtual ChangeProposal ChangeProposal { get; set; }
     
        public bool Linkable { get; private set; }

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected CommentSheet() { }


        public CommentSheet(bool linkable,int changePropId,int nationId,int docTypeId, int id = default(int)) : base(docTypeId,nationId,id)
        {
            ChangeProposalId = changePropId;
            Linkable = linkable;
        }



        [ForeignKey("ChangeProposal")]
        public int ChangeProposalId { get; private set; }
        
    }
}
