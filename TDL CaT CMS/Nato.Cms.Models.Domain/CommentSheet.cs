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
        public CommentSheet(string documentNumberBase, DocumentOwner originator, CapabilityTeamDocumentType type, int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {
      
        }

        /// <summary>
        /// Unique identifier for the document
        /// </summary>
        public override string DocumentNumber
        {
            get {return Title; }
        }

        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            //TODO: Additional checks required
        }
    }
}
