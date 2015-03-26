using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class ChangeProposalDocumentViewModelBuilder:DocumentViewModelBuilderBase
    {
        public override string ViewName
        {
            get { return "ChangeProposal"; }
        }

        public override DocumentViewModel ConstructViewModel()
        {
            throw new NotImplementedException();
        }
    }
}