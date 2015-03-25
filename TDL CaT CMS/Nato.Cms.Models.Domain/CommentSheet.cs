using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Comment sheet made against a change proposal or multi document group
    /// </summary>
    public class CommentSheet : Document
    {
     
        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected CommentSheet() { }

        /// <summary>
        /// Constructor
        /// </summary>        
        public CommentSheet(DocumentOwner originator,CapabilityTeamDocumentType type, int id = default(int)) : base(originator,type,id)
        {
      
        }

        /// <summary>
        /// Unique identifier for the document
        /// </summary>
        public override string DocumentNumber
        {
            get { throw new System.NotImplementedException(); }
        }
    }
}
