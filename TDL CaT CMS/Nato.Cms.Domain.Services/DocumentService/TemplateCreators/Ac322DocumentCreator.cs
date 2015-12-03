using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using Document = Nato.Cms.Models.Domain.Document;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates template streams for new AC/322 documents.
    /// </summary>
    class Ac322DocumentCreator : WordprocessingCreator
    {
        /// <summary>
        /// The document object the draft is being created.
        /// </summary>
        private readonly Ac322Document m_ac322Document;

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
        /// <param name="document">Document to use for metadata.</param>
        /// <param name="imsHeaderLogoService">Service to use for IMS header logos.</param>
        /// <param name="headerLogo">The header logo to use on the template.</param>
        public Ac322DocumentCreator(ClientContext sharePointContext, Document document, IImsHeaderLogoService imsHeaderLogoService, ImsHeaderLogo headerLogo)
            : base(sharePointContext, Ac322ContentType.CONTENT_TYPE_ID, document)
        {
            m_imsHeaderLogoService = imsHeaderLogoService;
            m_headerLogo = headerLogo;
            m_ac322Document = document as Ac322Document;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            using (var document = WordprocessingDocument.Open(templateStream, true))
            {
                document.ChangeDocumentType(WordprocessingDocumentType.Document);

                var openXmlMetadataHandler = OpenXmlWordprocessingMetadataHandlerFactory
                    .GetHandlerForDocumentType(m_ac322Document, document);
                openXmlMetadataHandler.Title = m_ac322Document.Title;

                SetHeaderLogo(document.MainDocumentPart.HeaderParts.First());

                document.MainDocumentPart.Document.Save();
                document.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Sets the AC/322 logo in the document header.
        /// </summary>
        /// <param name="headerDocumentPart">Header document part to update.</param>
        private void SetHeaderLogo(HeaderPart headerDocumentPart)
        {
            //Tag of the content control in the Word template.
            const string HEADER_LOGO_TAG = "Ac322HeaderLogo";

            var blockContainingLogo = headerDocumentPart.Header.GetBlockContainingContentControlTag(HEADER_LOGO_TAG);

            var blip = blockContainingLogo
                .Descendants<Drawing>().Single()
                .Descendants<Blip>().Single();

            var imagePart = headerDocumentPart.AddImagePart(ImagePartType.Png);
            var logoStream = m_imsHeaderLogoService.GetImsHeaderLogoStream(m_headerLogo);
            imagePart.FeedData(logoStream);

            blip.Embed = headerDocumentPart.GetIdOfPart(imagePart);

            //Removes placeholder button to insert an image into the content control.
            blockContainingLogo
                .Descendants<SdtProperties>().Single()
                .RemoveAllChildren<ShowingPlaceholder>();
        }
    }
}
