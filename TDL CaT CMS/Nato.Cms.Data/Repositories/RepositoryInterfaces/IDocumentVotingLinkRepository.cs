using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    public interface IDocumentVotingLinkRepository : IRepository<DocumentVotingLink>
    {
        void Save(List<DocumentVotingLink> docLinks);
    }
}
