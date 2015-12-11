using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims;
using Nato.Cms.Domain.Services.DocumentService.Models;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Ims;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates template streams for new AC/322 documents.
    /// </summary>
    class Ac322DocumentCreator : WordprocessingCreator
    {
        /// <summary>
        /// Service to use when working with IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoService m_imsHeaderLogoService;

        /// <summary>
        /// The header logo that will be used on the template.
        /// </summary>
        private readonly ImsHeaderLogo m_headerLogo;

        /// <summary>
        /// Creates a new creator for AC/322 documents.
        /// </summary>
        /// <param name="sharePointContext">SharePoint context to use when working with SharePoint.</param>
        /// <param name="documentModel">Document to use for metadata.</param>
        /// <param name="imsHeaderLogoService">Service to use for IMS header logos.</param>
        /// <param name="headerLogo">The header logo to use on the template.</param>
        public Ac322DocumentCreator(ClientContext sharePointContext, string contentTypeId, NewAc322Details documentModel, Revision unpublishedRevision, IImsHeaderLogoService imsHeaderLogoService)
            : base(sharePointContext, contentTypeId, unpublishedRevision)
        {
            m_imsHeaderLogoService = imsHeaderLogoService;
            m_headerLogo = documentModel.ImsHeaderLogo;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            var openXmlMetadataHandler = new Ac322MetadataSync(m_unpublishedRevision, new Ac322OpenXmlWordprocessingMetadataHandler(templateStream, null), m_imsHeaderLogoService, m_headerLogo);
            openXmlMetadataHandler.Sync();

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
