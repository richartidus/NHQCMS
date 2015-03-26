using System;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    class DocumentViewModelBuilderFactory
    {

        public IDocumentViewModelBuilder GetBuilder(Document document)
        {
            if (document is ChangeProposal)
            {
                return new ChangeProposalDocumentViewModelBuilder();
            }
            else if (document is Paper)
            {
                throw new NotSupportedException("Papers currently not supported");
            }

            throw new NotSupportedException("Supplied document type not supported");
        }

    }
}