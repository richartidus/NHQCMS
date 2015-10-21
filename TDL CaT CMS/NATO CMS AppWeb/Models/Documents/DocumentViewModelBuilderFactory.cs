using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    class DocumentViewModelBuilderFactory
    {
        /// <summary>
        /// Creates a view builder for the supplied document
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        public IDocumentViewModelBuilder GetBuilder(Document document)
        {
            if (document is ChangeProposal)
            {
                return new ChangeProposalDocumentViewModelBuilder();
            }
            if (document is Paper)
            {
                return new PaperDocumentViewModelBuilder();
            }
            if (document is CommentSheet)
            {
                return new CommentSheetDocumentViewModelBuilder();
            }

            throw new NotSupportedException("Supplied document type not supported");
        }

    }
}