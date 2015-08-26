using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// A proposed change to a configuration item
    /// </summary>
    public class ChangeProposal : Document
    {
        private ICollection<CommentSheet> m_CommentSheets = new List<CommentSheet>();
        private ICollection<Movement> m_movements = new List<Movement>();

        /// <summary>
        /// Used for the title on the multi documents.
        /// </summary>
        public int Number { get; private set; }
            
        /// <summary>
        /// Change proposed is mandatory for implementation by National and NATO systems
        /// </summary>
        public bool CoordinatedImplementationRequired { get; set; }

        /// <summary>
        /// When the proposed change would need to be implemented by 
        /// </summary>
        public DateTime? NatoEffectiveDate { get; set; }

        /// <summary>
        /// The edition of the configuration item being targeted
        /// </summary>
        public virtual ConfigurationItemEdition TargetEdition { get; set; }

        /// <summary>
        /// Unique identifier for the document
        /// </summary>
        public override string DocumentNumber
        {
            get
            {
                return GetPublishedRevisions().Any() ? string.Format("{0}", DocumentNumberBase) : string.Format("{0}-R0",DocumentNumberBase);
            }
        }

        /// <summary>
        /// The configuration item the change proposal is being raised against
        /// </summary>
        public virtual ConfigurationItem ConfigurationItem { get; private set; }

        /// <summary>
        /// The edition of the configuration item the change proposal was added into
        /// </summary>
        public virtual ConfigurationItemEdition EditionIncorporatedIn { get; set; }

        /// <summary>
        /// Comment made against the change proposal
        /// </summary>
        public virtual ICollection<CommentSheet> CommentSheets {
            get { return m_CommentSheets; }
            private set { m_CommentSheets = value; }
        }

        /// <summary>
        /// Group this change proposal is in
        /// </summary>
        public virtual ChangeProposalGroupBase ChangeProposalGroup { get; set; }

        /// <summary>
        /// The movements of this change proposal
        /// </summary>
        public virtual ICollection<Movement> Movements
        {
            get { return m_movements; }
            private set { m_movements = value; }
        }

        /// <summary>
        /// EF Constructor
        /// </summary>
        protected ChangeProposal() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="longNumber"></param>
        /// <param name="originator"></param>
        /// <param name="configurationItem"></param>
        /// <param name="number"></param>
        /// <param name="type"></param>
        /// <param name="id"></param>
        public ChangeProposal(string longNumber,DocumentOwner originator,  ConfigurationItem configurationItem, int number,CapabilityTeamDocumentType type, int id = default(int))
            : base(longNumber,originator,type, id)
        {
           
            ConfigurationItem = configurationItem;
            Number = number;
        }

        /// <summary>
        /// Current section change proposal
        /// </summary>
        /// <returns></returns>
        public Section CurrentSection()
        {
            //code!
            var nonArchivedSectionMovements = Movements.Where(m => m.Archived == false).OrderByDescending(m=>m.MovedTime).ThenByDescending(m=>m.Section.MovementOrder).Select(m=>m.Section);
            return nonArchivedSectionMovements.FirstOrDefault();
        }

        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            //TODO: Check in correct section
        }

        public Revision AddCommentSheet(DocumentOwner documentOwner, Meeting meeting, Classification classification, Releasability releasability)
        {
            var commentSheet = GetLatestCommentSheet(documentOwner, meeting);
            if (commentSheet == null)
            {
                commentSheet = new CommentSheet(DocumentNumber, documentOwner, null);
                CommentSheets.Add(commentSheet);
            }

            return commentSheet.NewRevision(meeting, classification, releasability);
        }

        private CommentSheet GetLatestCommentSheet(DocumentOwner documentOwner, Meeting meeting)
        {
            var documentOwnerCommentSheets = CommentSheets
                .Where(commentSheet => commentSheet.Originator.Id == documentOwner.Id 
                    && commentSheet.GetLatestRevision().Meeting.Id == meeting.Id
                    && commentSheet.DocumentNumber.Contains(DocumentNumber));

            return documentOwnerCommentSheets.FirstOrDefault();
        }
    }
}
