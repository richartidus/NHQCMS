using System.Collections.Generic;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class DocumentVotingLinkRepository : EntityFrameworkRepositoryBase<DocumentVotingLink,int>, IDocumentVotingLinkRepository
    {
        public DocumentVotingLinkRepository(CmsDbContext dbContext) : base(dbContext) { }

        public void Save(List<DocumentVotingLink> docLinks)
        {
            docLinks.ForEach(dl=>base.Save(dl));
        }
    }
}
