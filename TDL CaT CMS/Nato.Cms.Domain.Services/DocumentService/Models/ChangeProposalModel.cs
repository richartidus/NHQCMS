using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.Domain.Services.DocumentService.Models
{
    /// <summary>
    /// Document model with additional items for Change Proposal documents.
    /// </summary>
    public class ChangeProposalModel : DocumentModel
    {
        /// <summary>
        /// Gets or sets the Configuration Item for the Change Proposal.
        /// </summary>
        public ConfigurationItem ConfigurationItem { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Change Proposal required Co-ordinated Implementation.
        /// </summary>
        public bool CoordinatedImplementation { get; set; }

        /// <summary>
        /// Gets or sets the Multi Document group the change proposal belongs to (null for none).
        /// </summary>
        public MultiDocumentGroup MultiDocumentGroup { get; set; }

        /// <summary>
        /// Gets or sets the Change Proposal Type.
        /// </summary>
        public ChangeProposalType ChangeProposalType { get; set; }

        /// <summary>
        /// Gets or sets the Ned date.
        /// </summary>
        public DateTime? Ned { get; set; }

        /// <summary>
        /// Gets or sets the national code.
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// Gets or sets the Configuration Item Edition.
        /// </summary>
        public ConfigurationItemEdition TargetEdition { get; set; }
    }
}
