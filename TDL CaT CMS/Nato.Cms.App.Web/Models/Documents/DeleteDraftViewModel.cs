using System.ComponentModel.DataAnnotations;
using Microsoft.Office.Client.Education;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model containing the details of a view model deletion.
    /// </summary>
    public class DeleteDraftViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDraftViewModel"/> class.
        /// </summary>
        /// <param name="document">The <see cref="IDocument"/> to construct the view model from.</param>
        public DeleteDraftViewModel(IDocument document)
        {
            DocumentId = document.Id;
            DocumentNumber = document.GetUnpublishedRevision().DocumentNumberForRevision;
            IsLastDraft = document.OnlyContainsDrafts;
        }

        /// <summary>
        /// Gets or sets the identifier for the <see cref="IDocument"/> that the draft <see cref="Revision"/> is for.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the number of the <see cref="Revision"/> being deleted.
        /// </summary>
        [Display(Name = "Draft Number")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="IDocument"/> has one single draft
        /// <see cref="Revision"/> left.
        /// </summary>
        public bool IsLastDraft { get; set; }
    }
}