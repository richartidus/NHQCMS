using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Ac322
{
    /// <summary>
    /// View model for updating the metadata of AC322 documents.
    /// </summary>
    public class UpdateAc322DetailsViewModel : BaseUpdateImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322DetailsViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateAc322DetailsViewModel(Ac322Document document)
            : base(document)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322DetailsViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateAc322DetailsViewModel()
        {
        }
    }
}