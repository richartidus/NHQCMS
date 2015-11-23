using System;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an AC322 document
    /// </summary>
    public class Ac322Document : ImsDocument
    {
        /// <summary>
        /// The Related Document, for use by Extended Ac322 Documents.
        /// </summary>
        public Ac322Document RelatedDocument { get; private set; }

        /// <summary>
        /// Year of the document
        /// </summary>
        public int Year { get; private set; }

        /// <summary>
        /// The sequence number for the document
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// The Source group of the document
        /// </summary>
        public virtual Group SourceSubstructure { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        public Ac322DocumentSubType SubType { get; private set; }

        /// <summary>
        /// The action officer
        /// </summary>
        public virtual User ActionOfficer { get; set; }

        /// <summary>
        /// Date and time when comment or silence is due
        /// </summary>
        public DateTime? EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Where an action sheet is required
        /// </summary>
        public bool ActionSheetRequired { get; set; }

        /// <summary>
        /// The type of action to be taken with the document
        /// </summary>
        public Ac322ActionType ActionType { get; set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected Ac322Document()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originatingUser">User that created the document</param>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        /// <param name="subType">Sub Type of document </param>
        /// <param name="owner">Community that owns this document</param>
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        /// <param name="year">Year document was generated</param>
        /// <param name="number">Sequence number for the document</param>
        /// <param name="relatedDocument">The related document, for use by extended ac322 documents</param>
        public Ac322Document(int year, int number, Ac322DocumentSubType subType, Community owner, Group targetSubstructure,
            User originatingUser, string documentNumberBase, DocumentOwner originator, DocumentType type,int id = default(int), Ac322Document relatedDocument = null)
            : base(owner, targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
            Year = year;
            Number = number;
            SubType = subType;
            RelatedDocument = relatedDocument;
        }

    }
}
