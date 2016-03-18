namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an MCM Document
    /// </summary>
    public class McmDocument : ImsDocument
    {
        /// <summary>
        /// The minimum value for the sequence number part of the document number.
        /// </summary>
        public const int SequenceNumberMinimum = 1;

        /// <summary>
        /// The maximum value for the sequence number part of the document number.
        /// </summary>
        public const int SequenceNumberMaximum = 9999;

        /// <summary>
        /// EF constructor
        /// </summary>
        protected McmDocument()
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
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        public McmDocument(
            Group targetSubstructure,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int))
            : base(targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
        }
    }
}
