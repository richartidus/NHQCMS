using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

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
        /// The Change Proposal the Comment Sheet is for.
        /// </summary>
        public virtual ChangeProposal ChangeProposal { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>        
        public CommentSheet(string documentNumberBase, DocumentOwner originator, CapabilityTeamDocumentType type, int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {
      
        }

        /// <summary>
        /// Unique identifier for the document
        /// </summary>
        public override string DocumentNumber
        {
            get
            {
                return string.Format("{0}", DocumentNumberBase);
            }
        }

        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            //TODO: Additional checks required
        }
    }
}
