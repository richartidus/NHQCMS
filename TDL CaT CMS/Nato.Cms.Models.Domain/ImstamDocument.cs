using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an IMSTAM document in the CMS
    /// </summary>
    public class ImstamDocument : ImsDocument
    {
        /// <summary>
        /// Sequential number of the IMSTAM document
        /// </summary>
        public int Number { get; private set; }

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
        public ImstamDocument(int sequentialNumber, int year, Group targetSubstructure, User originatingUser, string documentNumberBase, DocumentOwner originator, DocumentType type, int id = default(int))
            : base(year, targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
            Number = sequentialNumber;
        }

    }
}
