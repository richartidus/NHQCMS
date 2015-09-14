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
        /// The Change Proposal the Comment Sheet is for (if single-link comment sheet).
        /// </summary>
        public virtual ChangeProposal ChangeProposal { get; set; }

        /// <summary>
        /// The Change Proposal Group Base the Comment Sheet is for (if multi-document comment sheet).
        /// </summary>
        public virtual ChangeProposalGroupBase ChangeProposalGroupBase { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>        
        public CommentSheet(string documentNumberBase, DocumentOwner originator, CapabilityTeamDocumentType type, int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {
      
        }

        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            //TODO: Additional checks required
        }

        protected override string GetDocumentNumberForRevision(int revisionNumber)
        {
            var documentNumber= DocumentNumberBase;
            if (revisionNumber > 0)
            {
                documentNumber = string.Format("{0}-R{1}", documentNumber, revisionNumber);
            }
            
            return documentNumber;
        }
    }
}
