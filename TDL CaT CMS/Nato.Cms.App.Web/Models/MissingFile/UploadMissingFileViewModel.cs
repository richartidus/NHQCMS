using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MissingFile
{
    /// <summary>
    /// View model for uploading a missing file to a <see cref="Revision"/>.
    /// </summary>
    public class UploadMissingFileViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UploadMissingFileViewModel"/> class.
        /// </summary>
        /// <param name="revision">Revision containing the missing file to be uploaded.</param>
        public UploadMissingFileViewModel(Revision revision)
        {
            RevisionId = revision.Id;
            RevisionDocumentNumber = revision.DocumentNumberForRevision;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadMissingFileViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UploadMissingFileViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Revision"/>.
        /// </summary>
        [Required]
        public int RevisionId { get; set; }

        /// <summary>
        /// Gets the document number for the <see cref="Revision"/>.
        /// </summary>
        /// <remarks>Private setter, this should only be populated server-side.</remarks>
        [DisplayName("Document Number")]
        public string RevisionDocumentNumber { get; }

        /// <summary>
        /// Gets or sets the uploaded file to use as the missing file.
        /// </summary>
        [Required]
        [DataType(DataType.Upload)]
        [DisplayName("File to Upload")]
        public HttpPostedFileBase UploadedFile { get; set; }
    }
}