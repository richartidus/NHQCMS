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
            var paperViewModel = m_ViewModel as PaperViewModel;
            paperViewModel.Type = m_Document.Type.Name;
            paperViewModel.PaperType = m_Document.PaperType;
        }

        public override string GetDocumentNumber()
        {
            var paper = m_Document as Paper;
            return paper.DocumentNumber;
        }
    }
}
