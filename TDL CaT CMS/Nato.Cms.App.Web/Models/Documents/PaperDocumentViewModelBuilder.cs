using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class PaperDocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        public override string ViewName
        {
            get { return "Paper"; }
        }

        public override DocumentViewModel ConstructViewModel()
        {
            return new PaperViewModel();
        }

        public override void AddConcretePropertiesToViewModel()
        {
            var paperViewModel = _viewModel as PaperViewModel;
            paperViewModel.Type = _document.Type.Name;
            paperViewModel.PaperType = _document.PaperType;
        }

        public override string GetDocumentNumber()
        {
            var paper = _document as Paper;
            return paper.DocumentNumber;
        }
    }
}
