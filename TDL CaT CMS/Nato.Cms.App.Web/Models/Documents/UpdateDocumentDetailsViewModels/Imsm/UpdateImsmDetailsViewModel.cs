using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imsm
{
    /// <summary>
    /// View model for updating the metadata of Imsm documents.
    /// </summary>
    public class UpdateImsmDetailsViewModel : BaseUpdateImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateImsmDetailsViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateImsmDetailsViewModel(ImsmDocument document)
            : base(document)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateImsmDetailsViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateImsmDetailsViewModel()
        {
        }
    }
}