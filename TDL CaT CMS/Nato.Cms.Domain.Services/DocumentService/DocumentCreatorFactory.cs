using Microsoft.SharePoint.Client;
using Nato.Cms.SharePoint;
using Nato.Cms.Models.Domain;
namespace Nato.Cms.Domain.Services.DocumentService
{
    public class DocumentCreatorFactory
    {
        public static IDocumentCreator GetBaseDocumentCreator(ClientContext sharePointContext, string sharePointContentTypeId, Document model)
        {
            return new BaseDocumentCreator(sharePointContext, sharePointContentTypeId, model);
        }

        public static IDocumentCreator GetChangeProposalDocumentCreator(ClientContext sharePointContext,
            ChangeProposal model)
        {
            return new ChangeProposalCreator(sharePointContext, model);
        }
    }
}
