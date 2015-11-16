using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.DocumentCreation.CapabilityTeamCreators;
using Nato.Cms.Models.Domain;
namespace Nato.Cms.Domain.Services.DocumentService
{
    public static class DocumentCreatorFactory
    {
        public static IDocumentCreator GetChangeProposalDocumentCreator(ClientContext sharePointContext,
            ChangeProposal model)
        {
            return new ChangeProposalCreator(sharePointContext, model);
        }
    }
}
