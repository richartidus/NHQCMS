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
            var paperViewModel = ViewModel as PaperViewModel;
            paperViewModel.Type = Document.Type.Name;
            paperViewModel.PaperType = Document.PaperType;
        }

        public override string GetDocumentNumber()
        {
            var paper = Document as Paper;
            return paper.DocumentNumber;
        }
    }
}
