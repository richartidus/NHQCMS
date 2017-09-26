using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    public class VoteResultsViewModel
    {
        [DisplayName("DLCP Number")]
        public string DlcpNumber { get; set; }

        public int DocId { get; set; }

        [DisplayName("Section")]
        public string SectionName { get; set; }

        public Dictionary<int, Section> Votes { get; set; }

        public Dictionary<int, string> VotingEntities { get; set; }

        /// <summary>
        /// The Sequence number for the change proposal
        /// </summary>
        public int ChangeProposalSequenceNumber { get; set; }

        /// <summary>
        /// Multi Document group number that the change proposal belongs to
        /// </summary>
        /// <remarks>Null if the CP is not part of a Multi Document group</remarks>
        public int? MultiDocumentNumber { get; set; }

        /// <summary>
        /// The Agenda order of the configuration item that proposal has been raised against
        /// </summary>
        public int ConfigurationItemAgendaOrder { get; set; }
    }
}
