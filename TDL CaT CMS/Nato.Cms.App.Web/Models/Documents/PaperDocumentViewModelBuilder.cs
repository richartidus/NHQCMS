using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// The builder for a <see cref="PaperViewModel"/>.
    /// </summary>
    public class PaperDocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        /// <summary>
        /// Gets the view name this model is for.
        /// </summary>
        public override string ViewName
        {
            get { return "Paper"; }
        }

        /// <summary>
        /// Construct the view model.
        /// </summary>
        /// <returns>The view model constructed.</returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new PaperViewModel();
        }

        /// <summary>
        /// Add the concrete properties to the view model.
        /// </summary>
        public override void AddConcretePropertiesToViewModel()
        {
            var paperViewModel = ViewModel as PaperViewModel;
            paperViewModel.Type = Document.Type.Name;
            paperViewModel.PaperType = Document.PaperType;
        }

        /// <summary>
        /// Retrieve the Document Number for the <see cref="Paper"/>.
        /// </summary>
        /// <returns>The Document Number for the <see cref="Paper"/>.</returns>
        public override string GetDocumentNumber()
        {
            var paper = Document as Paper;
            return paper.DocumentNumber;
        }

        /// <summary>
        /// Retrieve the <see cref="DocumentOwner"/> for the <see cref="Domain.Models.Document"/> the view model is for.
        /// </summary>
        /// <returns>The <see cref="DocumentOwner"/>. for the <see cref="Domain.Models.Document"/> the view model is for.</returns>
        protected override DocumentOwner GetDocumentOwner()
        {
            return User.GetDocumentOwner(Document.Group);
        }
    }
}
