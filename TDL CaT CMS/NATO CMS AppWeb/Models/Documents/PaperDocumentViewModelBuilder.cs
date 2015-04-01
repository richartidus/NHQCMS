using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class PaperDocumentViewModelBuilder:DocumentViewModelBuilderBase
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
        }

        public override string GetDocumentNumber()
        {
            var paper = m_Document as Paper;
            return paper.DocumentNumber;
        }
    }
}