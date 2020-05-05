using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;

namespace Nato.Cms.App.Web.Models.Nhqc3s
{
    /// <summary>
    /// View model for deleting an <see cref="Nhqc3sDocumentAttachment"/>.
    /// </summary>
    public class DeleteNhqc3sDocumentAttachmentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteNhqc3sDocumentAttachmentViewModel"/> class.
        /// </summary>
        /// <param name="attachment">Item the user is attempting to delete.</param>
        public DeleteNhqc3sDocumentAttachmentViewModel(Nhqc3sDocumentAttachment attachment)
        {
            Id = attachment.Id;
            DocumentNumberForRevision = attachment.AttachedRevision.DocumentName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteNhqc3sDocumentAttachmentViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteNhqc3sDocumentAttachmentViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="Nhqc3sDocumentAttachment"/> being deleted.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the document number of the revision.
        /// </summary>
        [DisplayName("Revision")]
        public string DocumentNumberForRevision { get; private set; }
    }
}
