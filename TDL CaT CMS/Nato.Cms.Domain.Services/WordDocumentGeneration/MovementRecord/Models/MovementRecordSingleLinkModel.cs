using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models
{
    /// <summary>
    /// Represents a Single Document <see cref="ChangeProposal"/> collection for display in the Movement Record.
    /// </summary>
    public class MovementRecordSingleLinkModel
    {
        /// <summary>
        /// Gets or sets the <see cref="ConfigurationItem"/> (group identifier).
        /// </summary>
        public ConfigurationItem ConfigurationItem { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ChangeProposal"/>s in the collection.
        /// </summary>
        public List<MovementRecordChangeProposalModel> ChangeProposals { get; set; }
            = new List<MovementRecordChangeProposalModel>();
    }
}
