using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    public interface IDocumentVotingLinkRepository : IBasicRepository<DocumentVotingLink, int>
    {
        void Save(List<DocumentVotingLink> docLinks);
    }
}
