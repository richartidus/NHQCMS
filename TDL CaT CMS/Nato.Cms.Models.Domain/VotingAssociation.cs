using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// For a given meeting, the Voting Association is stored.
    /// The Voting Association stores the cut off date for Revisions making their way
    /// into the voting period. If a document is approved after the Voting Association
    /// date, then the document is not added to the Voting Management.
    /// </summary>
    public class VotingAssociation : DataStoreEntityBase
    {
        /// <summary>
        /// The cut-off date for a document being allowed into a Meeting's Voting Period.
        /// </summary>
        public virtual DateTime VotingAssociationDate { get; set; }

        /// <summary>
        /// Voting Association belongs to a Meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }
    }
}
