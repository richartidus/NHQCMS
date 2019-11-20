using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Model builder for displaying standard IMS documents
    /// </summary>
    public class StandardImsDocumentViewModelBuilder : ImsDocumentViewModelBuilderBase
    {
        /// <summary>
        /// Gets the name of the view to be used
        /// </summary>
        public override string ViewName
        {
            get { return "StandardImsDocument"; }
        }

        /// <summary>
        /// Constructs the view model
        /// </summary>
        /// <returns>The view model constructed.</returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new StandardImsDocumentViewModel();
        }

        /// <summary>
        /// Adds additional properties specific to this view model type
        /// </summary>
        protected override void AddAdditionalConcretePropertiesToViewModel()
        {
            var viewModel = (StandardImsDocumentViewModel)ViewModel;
            var imsDocument = (ImsDocument)Document;

            viewModel.ParentDocument = imsDocument.ParentDocument;
            viewModel.SupplementaryDocuments = UnitOfWork.GetRepository<ImsDocument>()
                .Get(document => document.ParentDocument.Id == imsDocument.Id)
                .Where(document => document.GetPublishedRevisions().Any());
        }
    }
}
