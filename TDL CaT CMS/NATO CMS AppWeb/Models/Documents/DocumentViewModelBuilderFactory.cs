using System;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    internal class DocumentViewModelBuilderFactory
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

            if (document is Ac322Document)
            {
                return new Ac322DocumentViewModelBuilder();
            }

            if (document is McmDocument)
            {
                return new McmDocumentViewModelBuilder();
            }

            if (document is ImsDocument)
            {
                return new StandardImsDocumentViewModelBuilder();
            }

            throw new NotSupportedException("Supplied document type not supported");
        }
    }
}
