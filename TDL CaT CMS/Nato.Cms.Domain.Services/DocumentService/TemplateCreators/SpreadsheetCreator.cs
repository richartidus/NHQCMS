using System.IO;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    class SpreadsheetCreator : TemplateCreatorBase
    {
        private Revision m_unpublishedRevision;

        public SpreadsheetCreator(ClientContext sharePointContext, string sharePointContentTypeId,
            Revision unpublishedRevision)
            : base(sharePointContext, sharePointContentTypeId)
        {
            m_unpublishedRevision = unpublishedRevision;
        }

        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(templateStream, true))
            {
                //PopulateSlideMaster(spreadsheetDocument.GetSingleSlideMaster());

                //PopulateTitleSlide(spreadsheetDocument.GetSlideByPosition(TITLE_SLIDE_POSITION));
                //PopulateConclusionSlide(spreadsheetDocument.GetSlideByPosition(CONCLUSION_SLIDE_POSITION));

                //spreadsheetDocument.ChangeDocumentType(PresentationDocumentType.Presentation);
                //spreadsheetDocument.PresentationPart.Presentation.Save();
                spreadsheetDocument.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
