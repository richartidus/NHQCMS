using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.TemplateCreators;
using Nato.Cms.Models.Domain;
namespace Nato.Cms.Domain.Services.DocumentService
{
    public static class DocumentCreatorFactory
    {
        public static ITemplateCreator GetChangeProposalDocumentCreator(ClientContext sharePointContext,
            ChangeProposal model)
        {
            return new ChangeProposalCreator(sharePointContext, model);
        }
    }
}
