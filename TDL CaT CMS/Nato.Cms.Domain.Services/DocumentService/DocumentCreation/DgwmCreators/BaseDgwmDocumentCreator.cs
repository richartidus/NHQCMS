using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentCreation.DgwmCreators
{
    public abstract class BaseDgwmDocumentCreator : BaseDocumentCreator
    {
        protected BaseDgwmDocumentCreator(ClientContext sharePointContext, string sharePointContentTypeId, Document document)
            : base(sharePointContext, sharePointContentTypeId, document) { }
    }
}
