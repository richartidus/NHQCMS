using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals
{
    /// <summary>
    /// View model representing the updating of a <see cref="ChangeProposal"/> document.
    /// </summary>
    public class UpdateChangeProposalDetailsViewModel : BaseUpdateCapabilityTeamDocumentViewModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether the document is CIR.
        /// </summary>
        [DisplayName("CIR")]
        public bool Cir { get; set; }

        /// <summary>
        /// Gets or sets a value for the NED value.
        /// </summary>
        [DisplayName("NED")]
        [DataType(DataType.Date)]
        public DateTime? Ned { get; set; }

        /// <summary>
        /// Gets or sets the national code.
        /// </summary>
        [DisplayName("National Code")]
        public string NationalCode { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ConfigurationItem"/> entities available for selection.
        /// </summary>
        public SelectList ConfigurationItems { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ConfigurationItem"/> that has been selected.
        /// </summary>
        [DisplayName("Configuration Item")]
        [Required]
        public int ConfigurationItemId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ConfigurationItemEdition"/> that has been selected.
        /// </summary>
        /// <remarks>This field is now required, but nullable because some existing documents in system do not have a CI edition.</remarks>
        [Required]
        [DisplayName("Configuration Item Edition")]
        public int? ConfigurationItemEditionId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ConfigurationItemEdition"/> entities available for the current configuration item.
        /// </summary>
        public SelectList ConfigurationItemEditions { get; set; }
    }
}