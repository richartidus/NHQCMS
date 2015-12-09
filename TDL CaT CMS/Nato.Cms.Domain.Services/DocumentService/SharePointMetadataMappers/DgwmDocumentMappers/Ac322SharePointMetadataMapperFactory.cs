using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;
using File = Microsoft.SharePoint.Client.File;


namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.DgwmDocumentMappers
{
   static class Ac322SharePointMetadataMapperFactory
    {
       /// <summary>
       /// Return the relevant metadata mapper for an Ac322 Document - whether it is a mapper for the Ac322 document or
       /// of its subytypes.
       /// </summary>
       /// <param name="document">Document to retrieve mapper for</param>
       /// <param name="sharePointFile">Sharepoint file to provide to relevant mapper</param>
       /// <returns>Metadata Mapper for the document provided</returns>
       public static ISharePointMetadataMapper GetMapperforAc322Document(Document document, File sharePointFile)
       {
           var mapperToReturn = default(ISharePointMetadataMapper);
           var ac322Document = document as Ac322Document;

           if (ac322Document == null)
           {
               throw new NullReferenceException(
                   "Document associated with the revision could not be cast to an Ac322Document type.");
           }

           switch (ac322Document.SubType)
           {
               case Ac322DocumentSubType.ActionSheet:
                   mapperToReturn = new ActionSheetMetadataMapper(sharePointFile);
                   break;
               default:
                   mapperToReturn = new Ac322DocumentMetadataMapper(sharePointFile);
               break;
           }

           return mapperToReturn;
       }
    }
}
