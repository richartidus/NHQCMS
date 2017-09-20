using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Responsible for converting a Single Document into a Multi Document.
    /// </summary>
    public class SingleDocumentConverterViewModel
    {
        /// <summary>
        /// Gets or sets the document that is being converted from a Single Document into a Multi Document.
        /// </summary>
        public int SingleLinkChangeProposalId { get; set; }

        /// <summary>
        /// Gets or sets whether the change proposal is creating a new Multi Document or using an existing one.
        /// </summary>
        [DisplayName("New / Existing Multi Document")]
        [Required]
        public ChangeProposalExistingMultiLink? ExistingMultiLinks { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the existing Multi Document (not the MD number).
        /// </summary>
        [Required]
        [DisplayName("Existing Multi Document Number")]
        public int? ExistingMultilinkId { get; set; }

        /// <summary>
        /// Gets or sets list of existing Multi Document numbers.
        /// </summary>
        public SelectList ExistingMultiLinkNumbers { get; set; }
    }
}