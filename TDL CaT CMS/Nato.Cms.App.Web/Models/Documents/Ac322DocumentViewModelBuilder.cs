using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Builds the view model for viewing the details on an AC322 document
    /// </summary>
    public class Ac322DocumentViewModelBuilder : ImsDocumentViewModelBuilderBase
    {
        /// <summary>
        /// Name of the view to use when building displaying the document
        /// </summary>
        public override string ViewName
        {
            get { return "Ac322"; }
        }

        /// <summary>
        /// Builds the view model class
        /// </summary>
        /// <returns></returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new Ac322ViewModel();
        }

        /// <summary>
        /// Populate the Related Documents and the Documents patent Document
        /// </summary>
        protected override void AddAdditionalConcretePropertiesToViewModel()
        {
            var viewModel = (Ac322ViewModel)_viewModel;
            var ac322Document = (Ac322Document)_document;

            viewModel.ParentDocument = ac322Document.RelatedDocument;
            viewModel.RelatedDocuments = _unitOfWork.GetRepository<Ac322Document>()
                .Get(document => document.RelatedDocument.Id == ac322Document.Id)
                .Where(document => document.GetPublishedRevisions().Any());
        }
    }
}
