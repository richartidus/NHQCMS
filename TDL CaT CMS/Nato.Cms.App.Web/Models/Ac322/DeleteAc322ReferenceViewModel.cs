using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.App.Web.Models.Ac322
{
    /// <summary>
    /// View model for deleting an <see cref="Ac322DocumentReference"/>.
    /// </summary>
    public class DeleteAc322ReferenceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAc322ReferenceViewModel"/> class.
        /// </summary>
        /// <param name="ac322Reference">Item the user is attempting to delete.</param>
        public DeleteAc322ReferenceViewModel(Ac322DocumentReference ac322Reference)
        {
            Id = ac322Reference.Id;
            DocumentNumberForRevision = ac322Reference.AttachedRevision.DocumentNumberForRevision;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAc322ReferenceViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteAc322ReferenceViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="Ac322DocumentReference"/> being deleted.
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
