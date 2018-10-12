using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Mcm
{
    /// <summary>
    /// View model for updating the metadata of an <see cref="McmDocument"/>
    /// </summary>
    public class UpdateMcmDetailsViewModel : BaseUpdateImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMcmDetailsViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateMcmDetailsViewModel(McmDocument document)
            : base(document)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMcmDetailsViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateMcmDetailsViewModel()
        {
        }
    }
}