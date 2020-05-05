using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Builds the view model for viewing the details on an Nhqc3s document
    /// </summary>
    public class Nhqc3sDocumentViewModelBuilder : ImsDocumentViewModelBuilderBase
    {
        /// <summary>
        /// Name of the view to use when building displaying the document
        /// </summary>
        public override string ViewName
        {
            get { return "Nhqc3s"; }
        }

        /// <summary>
        /// Builds the view model class
        /// </summary>
        /// <returns></returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new Nhqc3sViewModel();
        }

        /// <summary>
        /// Populate the Related Documents and the Documents patent Document
        /// </summary>
        protected override void AddAdditionalConcretePropertiesToViewModel()
        {
            var viewModel = (Nhqc3sViewModel)ViewModel;
            var nhqc3sDocument = (Nhqc3sDocument)Document;

            viewModel.ParentDocument = nhqc3sDocument.ParentDocument;
            viewModel.SupplementaryDocuments = UnitOfWork.GetRepository<ImsDocument>()
                .Get(document => document.ParentDocument.Id == nhqc3sDocument.Id)
                .Where(document => document.GetPublishedRevisions().Any());
            viewModel.References = nhqc3sDocument.References;
            viewModel.Annexes = nhqc3sDocument.Annexes;
            viewModel.Enclosures = nhqc3sDocument.Enclosures;
            //viewModel.SilenceBroken = nhqc3sDocument.SilenceBroken;
        }
    }
}
