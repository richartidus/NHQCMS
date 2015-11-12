using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a revision of an IMS document
    /// </summary>
    public class ImsRevision:Revision
    {
        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected ImsRevision() { }

        /// <summary>
        /// Represents a revision of an IMS document
        /// </summary>
        /// <param name="revisionNumber">Number of the new revision of the <see cref="Document"/>.</param>
        /// <param name="classification">The Classification for this Document's revision.</param>
        /// <param name="releasability">The Releasability of the Document.</param>
        /// <param name="id">The Id of the Revision of the document. Set to a default int as this is created by Entity Framework.</param>
        public ImsRevision(int revisionNumber, Classification classification, Releasability releasability,
            Document document, int id = default (int))
            : base(revisionNumber, classification, releasability, document, id)
        {
        }
    }
}
