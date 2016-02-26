using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Responsible for converting a Single Link Document into a Multi-Link document.
    /// </summary>
    public class SingleDocumentConverterViewModel
    {
        /// <summary>
        /// Gets or sets the document that is being converted from a Single link into a multi-link.
        /// </summary>
        public int SingleLinkChangeProposalId { get; set; }

        /// <summary>
        /// Gets or sets whether the change proposal is creating a new multi link or using an existing one.
        /// </summary>
        [DisplayName("New / Existing Multi Document")]
        [Required]
        public ChangeProposalExistingMultiLink? ExistingMultiLinks { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the existing multi link (not the ML number).
        /// </summary>
        [Required]
        [DisplayName("Existing Multi Document Number")]
        public int? ExistingMultilinkId { get; set; }

        /// <summary>
        /// Gets or sets list of existing multilink numbers.
        /// </summary>
        public SelectList ExistingMultiLinkNumbers { get; set; }
    }
}