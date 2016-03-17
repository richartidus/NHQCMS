namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an IMSTAM document in the CMS
    /// </summary>
    public class ImstamDocument : ImsDocument
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected ImstamDocument()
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
        /// <param name="year">Year document was generated</param>
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        /// <param name="sequentialNumber">Sequential number of the document</param>
        public ImstamDocument(
            int sequentialNumber,
            int year,
            Group targetSubstructure,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int))
            : base(targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
            Year = year;
            Number = sequentialNumber;
        }

        /// <summary>
        /// Year of the document
        /// </summary>
        public int Year { get; private set; }

        /// <summary>
        /// Sequential number of the IMSTAM document
        /// </summary>
        public int Number { get; private set; }
    }
}
