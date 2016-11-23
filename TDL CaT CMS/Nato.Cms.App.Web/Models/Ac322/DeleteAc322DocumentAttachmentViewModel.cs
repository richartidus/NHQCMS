using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.App.Web.Models.Ac322
{
    /// <summary>
    /// View model for deleting an <see cref="Ac322DocumentAttachment"/>.
    /// </summary>
    public class DeleteAc322DocumentAttachmentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAc322DocumentAttachmentViewModel"/> class.
        /// </summary>
        /// <param name="attachment">Item the user is attempting to delete.</param>
        public DeleteAc322DocumentAttachmentViewModel(Ac322DocumentAttachment attachment)
        {
            Id = attachment.Id;
            DocumentNumberForRevision = attachment.AttachedRevision.DocumentNumberForRevision;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAc322DocumentAttachmentViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteAc322DocumentAttachmentViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="Ac322DocumentAttachment"/> being deleted.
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
