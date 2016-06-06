using System;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    /// <summary>
    /// SharePoint mapper for the <see cref="Ac322ContentType"/>.
    /// </summary>
    public class Ac322DocumentMetadataMapper : BaseDgwmDocumentMetadataMapper<Ac322ContentType>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentMetadataMapper"/> class.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public Ac322DocumentMetadataMapper(Revision revision, File sharePointFile)
            : base(revision, new Ac322ContentType(sharePointFile))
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
            ContentTypeInstance.DocumentNumbers = ac322Document.DocumentNumber;
            ContentTypeInstance.DocumentSubject = ac322Document.Title;
            ContentTypeInstance.GroupIdentification = ac322Document.SubmittedTo().Name;
            ContentTypeInstance.OriginalLanguage = "English";
            ContentTypeInstance.SignatureBlock = "Insert signature here...";
            ContentTypeInstance.SignatureHeader = "Note by the Secretary";
            ContentTypeInstance.Ac322DocumentType =
                EnumHelper.GetValueDisplayName<Ac322DocumentSubType>(ac322Document.SubType);
        }
    }
}
