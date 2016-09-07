using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Models;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Models;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Gets the correct Template Creator class for given documents.
    /// </summary>
    internal class TemplateCreatorFactory
    {
        /// <summary>
        /// The SharePoint ID of the content type the document will have.
        /// </summary>
        private readonly string m_contentTypeId;

        /// <summary>
        /// The CMS document model to create an OpenXML template for.
        /// </summary>
        private readonly DocumentModel m_documentModel;

        /// <summary>
        /// Service to use when working with group logos.
        /// </summary>
        private readonly IGroupLogoService m_groupLogoService;

        /// <summary>
        /// Service to use when working with IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoFileService m_imsHeaderLogoService;

        /// <summary>
        /// Context the template creator will use to access SharePoint.
        /// </summary>
        private readonly ClientContext m_sharePointContext;

        /// <summary>
        /// The revision to create a template for.
        /// </summary>
        private readonly Revision m_unpublishedRevision;

        /// <summary>
        /// Creates a new TemplateCreator factory using the passed objects.
        /// </summary>
        /// <param name="sharePointContext">Context the returned template creator will use to access SharePoint.</param>
        /// <param name="contentTypeId">The SharePoint ID of the content type the document will have.</param>
        /// <param name="documentModel">The document model to create an OpenXML template for.</param>
        /// <param name="unpublishedRevision">Revision to create a template of.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="groupLogoService">Service to use when working with group logos.</param>
        public TemplateCreatorFactory(
            ClientContext sharePointContext,
            string contentTypeId,
            DocumentModel documentModel,
            Revision unpublishedRevision,
            IImsHeaderLogoFileService imsHeaderLogoService,
            IGroupLogoService groupLogoService)
        {
            m_sharePointContext = sharePointContext;
            m_contentTypeId = contentTypeId;
            m_documentModel = documentModel;
            m_unpublishedRevision = unpublishedRevision;
            m_imsHeaderLogoService = imsHeaderLogoService;
            m_groupLogoService = groupLogoService;
        }

        /// <summary>
        /// Gets the TemplateCreator class for the document the factory is for.
        /// </summary>
        /// <returns>Correct TemplateCreator class for the document type.</returns>
        public ITemplateCreator GetTemplateCreatorForDocumentType()
        {
            var templateCreator = default(ITemplateCreator);

            if (m_documentModel is ChangeProposalModel)
            {
                templateCreator = new ChangeProposalCreator(m_sharePointContext, m_unpublishedRevision);
            }
            else if (m_documentModel is NewAc322Details)
            {
                var ac322Model = m_documentModel as NewAc322Details;

                if (m_documentModel.TemplateType == null || m_documentModel.TemplateType == TemplateType.Document)
                {
                    templateCreator = new Ac322DocumentCreator(
                        m_sharePointContext,
                        Ac322ContentType.CONTENT_TYPE_ID,
                        ac322Model,
                        m_unpublishedRevision,
                        m_imsHeaderLogoService);
                }
                else if (m_documentModel.TemplateType == TemplateType.Spreadsheet)
                {
                    templateCreator = new SpreadsheetCreator(
                        m_sharePointContext,
                        m_contentTypeId,
                        m_unpublishedRevision);
                }
            }
            else if (m_documentModel is PresentationModel)
            {
                templateCreator = new PresentationCreator(
                    m_sharePointContext,
                    m_unpublishedRevision,
                    m_groupLogoService,
                    m_documentModel.Author);
            }
            else if (m_documentModel.TemplateType == null || m_documentModel.TemplateType == TemplateType.Document)
            {
                templateCreator = new WordprocessingCreator(m_sharePointContext, m_contentTypeId, m_unpublishedRevision);
            }
            else if (m_documentModel.TemplateType == TemplateType.Spreadsheet)
            {
                templateCreator = new SpreadsheetCreator(m_sharePointContext, m_contentTypeId, m_unpublishedRevision);
            }
            else
            {
                throw new NotImplementedException("Unknown template type.");
            }

            return templateCreator;
        }
    }
}
