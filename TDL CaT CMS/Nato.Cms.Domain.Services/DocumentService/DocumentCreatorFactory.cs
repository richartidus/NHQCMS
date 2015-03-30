using Microsoft.SharePoint.Client;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class DocumentCreatorFactory
    {
        public static IDocumentCreator GetBaseDocumentCreator(ClientContext sharePointContext, SharePointContentTypes sharePointContentType, DocumentModel model)
        {
            return new BaseDocumentCreator(sharePointContext, sharePointContentType, model);
        }

        public static IDocumentCreator GetChangeProposalDocumentCreator(ClientContext sharePointContext,
            ChangeProposalModel model)
        {
            return new ChangeProposalCreator(sharePointContext, model);
        }
    }
}
