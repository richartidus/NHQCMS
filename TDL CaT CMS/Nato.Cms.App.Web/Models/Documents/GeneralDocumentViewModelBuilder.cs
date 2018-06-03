using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Builder for a <see cref="GeneralDocumentViewModel"/>.
    /// </summary>
    public class GeneralDocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        /// <summary>
        /// Gets the View Name that is being constructed.
        /// </summary>
        public override string ViewName
        {
            get { return "GeneralDocument"; }
        }

        /// <summary>
        /// Gets the view model, cast from the base view model.
        /// </summary>
        private GeneralDocumentViewModel GeneralDocumentViewModel => ViewModel as GeneralDocumentViewModel;

        /// <summary>
        /// Gets the document, cast from the base view model.
        /// </summary>
        private GeneralDocument GeneralDocument => Document as GeneralDocument;

        /// <summary>
        /// Add concrete properties to the view model.
        /// </summary>
        public override void AddConcretePropertiesToViewModel()
        {
            GeneralDocumentViewModel.DateOfDocument = GeneralDocument.Date;
        }

        /// <summary>
        /// Construc the view model.
        /// </summary>
        /// <returns>The constructed view model.</returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new GeneralDocumentViewModel();
        }

        /// <summary>
        /// Retrieve the <see cref="Document.DocumentNumber"/> for the <see cref="GeneralDocument"/>.
        /// </summary>
        /// <returns>Document number for the <see cref="GeneralDocument"/>.</returns>
        public override string GetDocumentNumber()
        {
            var document = Document as GeneralDocument;
            return document.DocumentNumber;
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