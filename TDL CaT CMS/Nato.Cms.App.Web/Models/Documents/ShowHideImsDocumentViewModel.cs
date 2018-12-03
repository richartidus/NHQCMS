using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model for showing / hiding <see cref="ImsDocument"/>s.
    /// </summary>
    public class ShowHideImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ShowHideImsDocumentViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the document.</param>
        public ShowHideImsDocumentViewModel(int id)
        {
            DocumentId = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShowHideImsDocumentViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public ShowHideImsDocumentViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ImsDocument"/> to show / hide.
        /// </summary>
        [Required]
        public int? DocumentId { get; set; }
    }
}