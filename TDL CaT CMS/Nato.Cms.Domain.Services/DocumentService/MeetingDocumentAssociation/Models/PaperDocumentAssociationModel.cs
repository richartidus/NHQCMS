using System.Web;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.DocumentService.Models;

namespace Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation.Models
{
    /// <summary>
    /// Model for document association.
    /// </summary>
    public class PaperDocumentAssociationModel : DocumentModel
    {
        /// <summary>
        /// Gets or sets the File that is being associated.
        /// </summary>
        public HttpPostedFileBase UploadedFile { get; set; }

        /// <summary>
        /// Gets or sets the type of the file.
        /// </summary>
        public PaperDocumentType PaperDocumentType { get; set; }

        /// <summary>
        /// Gets or sets the selected sequence number if the <see cref="AutoGenerateSequenceNumber"/> is set to true.
        /// </summary>
        public int? SelectedSequenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DocumentOwner"/>.
        /// </summary>
        public DocumentOwner DocumentOwner { get; set; }
    }
}
