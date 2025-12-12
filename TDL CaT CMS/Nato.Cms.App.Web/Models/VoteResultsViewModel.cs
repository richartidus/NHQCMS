using Nato.Cms.Domain.Models;
using System.Collections.Generic;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// The view model for voting results on a <see cref="Document"/>.
    /// </summary>
    public class VoteResultsViewModel
    {
        /// <summary>
        /// Gets or sets The DLCP number for the <see cref="Document"/> being voted on.
        /// </summary>
        [DisplayName("DLCP Number")]
        public string DlcpNumber { get; set; }

        /// <summary>
        /// Gets or sets the id of the <see cref="Document"/> being voted on.
        /// </summary>
        public int DocId { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="Section"/> for the <see cref="Document"/>.
        /// </summary>
        [DisplayName("Section")]
        public string SectionName { get; set; }

        /// <summary>
        /// Gets or sets the votes for the <see cref="Document"/>.
        /// </summary>
        public Dictionary<int, Section> Votes { get; set; }

        /// <summary>
        /// Gets or sets the voting entities for the <see cref="Document"/>.
        /// </summary>
        public Dictionary<int, string> VotingEntities { get; set; }

        /// <summary>
        /// Gets or sets the Sequence number for a <see cref="ChangeProposal"/>
        /// </summary>
        public int ChangeProposalSequenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the Multi Document group number that a <see cref="ChangeProposal"/> belongs to
        /// </summary>
        /// <remarks>Null if the CP is not part of a Multi Document group</remarks>
        public int? MultiDocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="ConfigurationItem"/>.
        /// </summary>
        public string ConfigurationItemName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="VotingPeriod"/> for the <see cref="Document"/>
        /// has expired prematurely.
        /// </summary>
        public bool IsVotingExpiredPrematurely { get; set; }
    }
}
