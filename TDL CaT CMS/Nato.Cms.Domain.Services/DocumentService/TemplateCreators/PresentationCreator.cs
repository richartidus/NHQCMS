using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using Shape = DocumentFormat.OpenXml.Presentation.Shape;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.GroupLogoService;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates an OpenXML presentation from a template.
    /// </summary>
    class PresentationCreator : TemplateCreatorBase
    {
        private Revision m_unpublishedRevision;

        private IGroupLogoService m_groupLogoService;

        public PresentationCreator(ClientContext sharePointContext, Revision revision, IGroupLogoService groupLogoService)
            : base(sharePointContext, PresentationContentType.CONTENT_TYPE_ID)
        {
            m_unpublishedRevision = revision;
            m_groupLogoService = groupLogoService;
        }

        /// <summary>
        /// Gets a stream containing a generated document as an OpenXML presentation document.
        /// </summary>
        /// <returns>Stream containing generated presentation document.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            using (var presentationDocument = PresentationDocument.Open(templateStream, true))
            {
                //var metadataSyncFactory = new MetadataSyncFactory(Document.GetUnpublishedRevision(),
                //    wordprocessingDocument);
                //var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
                //metadataSync.Sync();

                var allShapes = new List<Shape>();
                var allDocumentNumberPlaceholders = new List<Shape>();
                foreach (var slidePart in presentationDocument.PresentationPart.SlideMasterParts)
                {
                    allShapes.AddRange(slidePart.SlideMaster.Descendants<Shape>());
                    allDocumentNumberPlaceholders.AddRange(allShapes.Where(shpe => shpe.NonVisualShapeProperties.NonVisualDrawingProperties.Name == "Document Number"));
                }

                foreach (var documentNumberPlaceholder in allDocumentNumberPlaceholders)
                {
                    documentNumberPlaceholder.Descendants<Run>().Single().Text = new Text(m_unpublishedRevision.DocumentNumberForRevision);
                }

                SetGroupLogo(presentationDocument);

                presentationDocument.ChangeDocumentType(PresentationDocumentType.Presentation);
                presentationDocument.PresentationPart.Presentation.Save();
                presentationDocument.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Sets the group logo on the slide master.
        /// </summary>
        /// <param name="presentation">The PresentationDocument to update the logo of.</param>
        private void SetGroupLogo(PresentationDocument presentation)
        {
            //The name of the shape that contains the Group Logo.
            const string GROUP_LOGO_SHAPE_NAME = "Group Logo";

            var groupSubmittedTo = m_unpublishedRevision.Document.SubmittedTo();
            var logoStream = m_groupLogoService.GetGroupLogoStream(groupSubmittedTo);

            var shapeTree = presentation.PresentationPart.SlideMasterParts.Single().SlideMaster.GetShapeTree();
            var groupLogoShape = shapeTree.GetShapeByName(GROUP_LOGO_SHAPE_NAME);

            groupLogoShape.FillUsingImage(presentation.PresentationPart.SlideMasterParts.Single(), logoStream);
        }
    }
}
