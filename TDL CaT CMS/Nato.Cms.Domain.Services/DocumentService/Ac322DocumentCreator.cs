using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using Document = Nato.Cms.Models.Domain.Document;

namespace Nato.Cms.Domain.Services.DocumentService
{
    class Ac322DocumentCreator : BaseDocumentCreator
    {
        private IImsHeaderLogoService m_imsHeaderLogoService;

        private ImsHeaderLogo m_headerLogo;

        public Ac322DocumentCreator(ClientContext sharePointContext, Document document, IImsHeaderLogoService imsHeaderLogoService, ImsHeaderLogo headerLogo)
            : base(sharePointContext, Ac322ContentType.CONTENT_TYPE_ID, document)
        {
            m_imsHeaderLogoService = imsHeaderLogoService;
            m_headerLogo = headerLogo;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateDocumentStream()
        {
            var templateStream = GetTemplate();

            using (var document = WordprocessingDocument.Open(templateStream, true))
            {
                SetServerDocumentProperties(document, GetBaseProperties());

                document.PackageProperties.Title = m_document.Title;

                document.ChangeDocumentType(WordprocessingDocumentType.Document);

                var logoStream = m_imsHeaderLogoService.GetImsHeaderLogoStream(m_headerLogo);
                UpdatePictureContentControlByTag(document.MainDocumentPart.Parts, document.MainDocumentPart.HeaderParts.Single(), document.MainDocumentPart.HeaderParts.Single().Header, "Ac322HeaderLogo", logoStream);

                document.MainDocumentPart.Document.Save();
                document.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        private void UpdatePictureContentControlByTag(IEnumerable<IdPartPair> partPairs, HeaderPart part, OpenXmlPartRootElement documentPart, string tag, Stream newPictureStream)
        {
            var containingBlock =
                documentPart.Descendants<SdtBlock>().Single(stdBlock => stdBlock.Descendants<SdtProperties>().SingleOrDefault(sdtProperties => sdtProperties.GetFirstChild<Tag>().Val == tag) != null);

            var drawing = containingBlock.Descendants<Drawing>().Single();
            var blip = drawing.Descendants<Blip>().Single();
            var embed = blip.Embed;

            var partPair = partPairs.Where(partPari => partPari.RelationshipId == embed).Single();

            var imagepart = part.AddImagePart(ImagePartType.Png);
            imagepart.FeedData(newPictureStream);
            blip.Embed = part.GetIdOfPart(imagepart);
        }
    }
}
