using System;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
    internal static class Ac322SharePointMetadataMapperFactory
    {
        /// <summary>
        /// Return the relevant metadata mapper for an AC/322 Document - whether it is a mapper for the AC/322 document or
        /// one of its sub-types.
        /// </summary>
        /// <param name="revision">Revision to retrieve mapper for.</param>
        /// <param name="sharePointFile">SharePoint file to provide to relevant mapper for.</param>
        /// <returns>Metadata Mapper for the document provided.</returns>
        public static IMetadataSync GetMapperforAc322Document(Revision revision, File sharePointFile)
        {
            var mapperToReturn = default(IMetadataSync);
            var ac322Document = revision.Document as Ac322Document;

            if (ac322Document == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to an Ac322Document type.");
            }

            switch (ac322Document.SubType)
            {
                case Ac322DocumentSubType.ActionSheet:
                    mapperToReturn = new ActionSheetMetadataMapper(revision, sharePointFile);
                    break;
                default:
                    mapperToReturn = new Ac322DocumentMetadataMapper(revision, sharePointFile);
                    break;
            }

            return mapperToReturn;
        }
    }
}
