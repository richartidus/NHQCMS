using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.Models.IMS
{
    /// <summary>
    /// Details to use when generating a new <see cref="McmDocument"/>.
    /// </summary>
    public class NewMcmDocumentDetails : DocumentModel
    {
        /// <summary>
        /// Gets or sets the document number to use.
        /// </summary>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the year of the document.
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Gets or sets the action officer.
        /// </summary>
        public User ActionOfficer { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether French translation is required.
        /// </summary>
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Gets or sets remarks made by the originator.
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> creating the document.
        /// </summary>
        public User DocumentCreator { get; set; }
    }
}
