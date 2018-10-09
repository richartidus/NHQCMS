using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Nhqc3s
{
    /// <summary>
    /// View model for updating the metadata of an NHQC3S document.
    /// </summary>
    public class UpdateNhqc3sDetailsViewModel : BaseUpdateImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateNhqc3sDetailsViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateNhqc3sDetailsViewModel(ImsDocument document)
            : base(document)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateNhqc3sDetailsViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateNhqc3sDetailsViewModel()
        {
        }
    }
}