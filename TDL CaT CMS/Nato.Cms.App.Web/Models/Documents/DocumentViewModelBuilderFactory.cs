using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Factory that returns the correct view model builder for a document.
    /// </summary>
    internal class DocumentViewModelBuilderFactory
    {
        /// <summary>
        /// Creates a view builder for the supplied document
        /// </summary>
        /// <param name="document">Document to get the builder for.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <returns>Builder for the provided document.</returns>
        public IDocumentViewModelBuilder GetBuilder(Document document, IDocumentRevisionService documentRevisionService)
        {
            if (document is ChangeProposal)
            {
                return new ChangeProposalDocumentViewModelBuilder(documentRevisionService);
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

            if (document is Nhqc3sDocument)
            {
                return new Nhqc3sDocumentViewModelBuilder();
            }

            if (document is ImsDocument)
            {
                return new StandardImsDocumentViewModelBuilder();
            }

            if (document is GeneralDocument)
            {
                return new GeneralDocumentViewModelBuilder();
            }

            throw new NotSupportedException("Supplied document type not supported");
        }
    }
}
