using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model containing the details of a view model publication.
    /// </summary>
    public class PublishDraftViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PublishDraftViewModel"/> class.
        /// </summary>
        /// <param name="document">The <see cref="IDocument"/> to construct the view model from.</param>
        public PublishDraftViewModel(IDocument document)
        {
            DocumentId = document.Id;
            DocumentNumber = document.GetUnpublishedRevision().DocumentNumberForRevision;
        }

        /// <summary>
        /// Gets or sets the identifier for the <see cref="IDocument"/> that the draft <see cref="Revision"/> is for.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the number of the <see cref="Revision"/> being published.
        /// </summary>
        [Display(Name = "Draft Number")]
        public string DocumentNumber { get; set; }
    }
}