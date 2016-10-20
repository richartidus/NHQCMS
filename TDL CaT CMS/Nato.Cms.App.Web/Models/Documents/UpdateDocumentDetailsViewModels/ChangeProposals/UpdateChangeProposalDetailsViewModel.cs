using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals
{
    /// <summary>
    /// View model representing the updating of a <see cref="ChangeProposal"/> document.
    /// </summary>
    public class UpdateChangeProposalDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="ChangeProposal"/> that the view model represents.
        /// </summary>
        public int ChangeProposalId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Revision"/> that is currently in draft.
        /// </summary>
        public int RevisionId { get; set; }

        /// <summary>
        /// Gets or sets the title of the <see cref="ChangeProposal"/> that the view model represents.
        /// </summary>
        [Required]
        public string Title { get; set; }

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
        /// Gets or sets a value indicating whether the <see cref="Revision"/> is the first revision.
        /// </summary>
        public bool IsFirstRevision { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> entities for selection.
        /// </summary>
        public SelectList Releasabilities { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="Releasability"/>.
        /// </summary>
        [Required]
        [DisplayName("Releasability")]
        public int ReleasabilityId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> entities available for selection.
        /// </summary>
        public SelectList Classifications { get; set; }

        /// <summary>
        /// Gets or sets the Id of the selected.
        /// </summary>
        [Required]
        [DisplayName("Classification")]
        public int ClassificationId { get; set; }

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
        [DisplayName("Target Configuration Item Edition")]
        public int? ConfigurationItemEditionId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ConfigurationItemEdition"/> entities available for the current configuration item.
        /// </summary>
        public SelectList ConfigurationItemEditions { get; set; }

        /// <summary>
        /// Gets or sets the selected communities/nations for Originators Choice (if selected as a releasability).
        /// </summary>
        [DisplayName("Originators Choice")]
        public ReleasabilityMembersViewModelModal OriginatorsChoice { get; set; }
            = new ReleasabilityMembersViewModelModal();

        /// <summary>
        /// Gets or sets the Originators choice releasability.
        /// </summary>
        /// <remarks>Used in JS to work out when Originators Choice has been selected.</remarks>
        public Releasability OriginatorsChoiceReleasability { get; set; }
    }
}