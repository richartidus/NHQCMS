using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class CommentSheetDocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        public override string ViewName
        {
            get { return "CommentSheet"; }
        }

        private CommentSheet m_commentSheet { get { return m_Document as CommentSheet; } }
        private CommentSheetViewModel m_commentSheetViewModel { get { return m_ViewModel as CommentSheetViewModel; } }

        public override DocumentViewModel ConstructViewModel()
        {
            return new CommentSheetViewModel();
        }

        public override string GetDocumentNumber()
        {
            return m_commentSheet.DocumentNumberBase;
        }

        public override void AddConcretePropertiesToViewModel() { }
    }
}