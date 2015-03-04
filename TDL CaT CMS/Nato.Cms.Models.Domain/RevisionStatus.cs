using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents the status of a document
    /// </summary>
    public enum RevisionStatus : byte
    {
        /// <summary>
        /// Document is a draft and is only visible to the Nation that submitted it
        /// </summary>
        Draft = 1,
        /// <summary>
        /// The document has been accepted and is visible to the community
        /// </summary>
        Accepted = 2,
        /// <summary>
        /// The document has been withdrawn from the community
        /// </summary>
        Withdrawn = 3,
        /// <summary>
        /// document is pending acceptance by the HoD
        /// </summary>
        Pending = 4,
    }

    public enum CommentStatus : byte
    {
        Active=1,

        Inactive=0,
    }
}
