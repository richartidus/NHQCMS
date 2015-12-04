using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Gets the correct Template Creator class for given documents.
    /// </summary>
    class TemplateCreatorFactory
    {
        /// <summary>
        /// Context the template creator will use to access SharePoint.
        /// </summary>
        private readonly ClientContext m_sharePointContext;

        /// <summary>
        /// The SharePoint ID of the content type the document will have.
        /// </summary>
        private readonly string m_contentTypeId;

        /// <summary>
        /// The CMS document model to create an OpenXML template for.
        /// </summary>
        private readonly Document m_document;

        /// <summary>
        /// Creates a new TemplateCreator factory using the passed objects.
        /// </summary>
        /// <param name="sharePointContext">Context the returned template creator will use to access SharePoint.</param>
        /// <param name="contentTypeId">The SharePoint ID of the content type the document will have.</param>
        /// <param name="document">The CMS document model to create an OpenXML template for.</param>
        public TemplateCreatorFactory(ClientContext sharePointContext, string contentTypeId, Document document)
        {
            m_sharePointContext = sharePointContext;
            m_contentTypeId = contentTypeId;
            m_document = document;
        }

        /// <summary>
        /// Gets the TemplateCreator class for the document the factory is for.
        /// </summary>
        /// <returns>Correct TemplateCreator class for the document type.</returns>
        public ITemplateCreator GetTemplateCreatorForDocumentType()
        {
            var templateCreator = default(ITemplateCreator);

            switch (m_document.Type.Name)
            {
                //case "Presentation":
                //    templateCreator = new PresentationCreator(m_sharePointContext, m_contentTypeId, m_document);
                //    break;
                case "Change Proposal":
                    var changeProposal = m_document as ChangeProposal;
                    templateCreator = new ChangeProposalCreator(m_sharePointContext, changeProposal);
                    break;
                case "AC/322":
                    //templateCreator = new Ac322DocumentCreator(m_sharePointContext, m_contentTypeId, m_document);
                    break;
                default:
                    templateCreator = new WordprocessingCreator(m_sharePointContext, m_contentTypeId, m_document);
                    break;
            }

            return templateCreator;
        }
    }
}
