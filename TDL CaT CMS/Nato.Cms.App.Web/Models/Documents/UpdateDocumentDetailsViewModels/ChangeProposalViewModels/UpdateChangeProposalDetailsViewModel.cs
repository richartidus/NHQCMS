using System;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposalViewModels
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
        /// Gets or sets the title of the <see cref="ChangeProposal"/> that the view model represents
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document is CIR.
        /// </summary>
        public bool CIR { get; set; }

        /// <summary>
        /// Gets or sets a value for the NED value.
        /// </summary>
        public DateTime? NED { get; set; }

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
        public int ReleasabilityId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> entities available for selection.
        /// </summary>
        public SelectList Classifications { get; set; }

        /// <summary>
        /// Gets or sets the Id of the selected.
        /// </summary>
        public int ClassificationId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ConfigurationItem"/> entities available for selection.
        /// </summary>
        public SelectList ConfigurationItems { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ConfigurationItem"/> that has been selected.
        /// </summary>
        public int ConfigurationItemId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ConfigurationItemEdition"/> that has been selected.
        /// </summary>
        public int? ConfigurationItemEditionId { get; set; }
    }
}