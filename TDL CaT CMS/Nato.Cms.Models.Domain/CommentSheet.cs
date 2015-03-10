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
     
        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected CommentSheet() { }

        /// <summary>
        /// Constructor
        /// </summary>        
        public CommentSheet(ChangeProposal changeProposal,DocumentOwner originator,CapabilityTeamDocumentType type, int id = default(int)) : base(originator,type,id)
        {
            ChangeProposal = changeProposal;        
        }
        
    }
}
