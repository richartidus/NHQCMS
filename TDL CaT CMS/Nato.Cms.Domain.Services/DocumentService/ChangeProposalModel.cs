using System;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Document model with additional items for Change Proposal documents.
    /// </summary>
    public class ChangeProposalModel : DocumentModel
    {
        /// <summary>
        /// The Configuration Item for the Change Proposal.
        /// </summary>
        public ConfigurationItem ConfigurationItem { get; set; }

        /// <summary>
        /// The group the Change Proposal belongs to.
        /// </summary>
        public Group Group { get; set; }

        /// <summary>
        /// Whether the Change Proposal required Co-ordinated Implementation.
        /// </summary>
        public bool CoordinatedImplementation { get; set; }

        /// <summary>
        /// The multi document group the change proposal belongs to (null for none).
        /// </summary>
        public MultiDocumentGroup MultiDocumentGroup { get; set; }

        public ChangeProposalType ChangeProposalType { get; set; }

        public DateTime? Ned { get; set; }

        public ConfigurationItemEdition TargetEdition { get; set; }
    
    }

}
