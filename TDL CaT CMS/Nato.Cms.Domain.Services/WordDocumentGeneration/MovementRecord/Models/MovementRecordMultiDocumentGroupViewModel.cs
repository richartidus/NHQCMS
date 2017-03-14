using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models
{
    /// <summary>
    /// Represents a Multi document group for display in the movement record
    /// </summary>
    public class MovementRecordMultiDocumentGroupViewModel
    {
        public MovementRecordMultiDocumentGroupViewModel()
        {
            ChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
        }

        /// <summary>
        /// The multi document group domain model
        /// </summary>
        public MultiDocumentGroup MultiDocumentGroup { get; set; }

        /// <summary>
        /// Change Proposals in the group
        /// </summary>
        public List<MovementRecordChangeProposalItemViewModel> ChangeProposals { get; set; }
    }
}
