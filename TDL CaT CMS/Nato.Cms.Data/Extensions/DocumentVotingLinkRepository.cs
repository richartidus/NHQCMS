using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extensions to generic repository to make it a <see cref="DocumentVotingLink"/> 
    /// </summary>
    public static class DocumentVotingLinkRepository
    {

        public static void Save(this GenericRepository<DocumentVotingLink> repository,
            IEnumerable<DocumentVotingLink> documentLinks, VotingPeriod votingPeriod)
        {
            foreach (var documentVotingLink in documentLinks)
            {
                if (documentVotingLink.Revision.ApprovedDate <= votingPeriod.VotingAssociationDate)
                    repository.Save(documentVotingLink);
            }
        }

    }
}
