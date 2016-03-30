using System;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an AC322 document
    /// </summary>
    public class Ac322Document : ImsDocument
    {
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
        public Ac322Document(
            int year,
            int number,
            Ac322DocumentSubType subType,
            Community owner,
            Group targetSubstructure,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int),
            Ac322Document relatedDocument = null)
            : base(targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
            Year = year;
            Owner = owner;
            Number = number;
            SubType = subType;
            RelatedDocument = relatedDocument;
        }

        /// <summary>
        /// Year of the document
        /// </summary>
        public int Year { get; private set; }

        /// <summary>
        /// The Related Document, for use by Extended Ac322 Documents.
        /// </summary>
        public virtual Ac322Document RelatedDocument { get; private set; }

        /// <summary>
        /// The sequence number for the document
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// The Source group of the document
        /// </summary>
        public virtual Group SourceSubstructure { get; set; }

        /// <summary>
        /// The Community that owns this document
        /// </summary>
        public virtual Community Owner { get; private set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        public Ac322DocumentSubType SubType { get; private set; }

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public override bool CanStartCollaborationOnDocument(User user)
        {
            return OriginatingUser.Id == user.Id;
        }
    }
}
