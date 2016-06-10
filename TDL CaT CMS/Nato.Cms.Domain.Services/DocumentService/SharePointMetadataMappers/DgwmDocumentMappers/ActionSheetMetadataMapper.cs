using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    /// <summary>
    /// SharePoint mapper for the <see cref="ActionSheetContentType"/>.
    /// </summary>
    internal class ActionSheetMetadataMapper : BaseDgwmDocumentMetadataMapper<ActionSheetContentType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionSheetMetadataMapper"/> class.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public ActionSheetMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new ActionSheetContentType(sharePointFile))
        {
        }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        protected override void UpdateAdditionalMetadata()
        {
            var ac322Document = Revision.Document as Ac322Document;

            if (ac322Document == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }

            ContentTypeInstance.ActionOfficerName = ac322Document.FormattedActionOfficers();
            ContentTypeInstance.SignatureBlock = "Insert signature here...";
            ContentTypeInstance.Originator = ac322Document.FormattedActionOfficers();
            ContentTypeInstance.Addressee = ac322Document.Addressee;
            ContentTypeInstance.SeenBy = string.Empty;
            ContentTypeInstance.ConcurrenceBy = string.Empty;
            ContentTypeInstance.InputFrom = string.Empty;
        }
    }
}
