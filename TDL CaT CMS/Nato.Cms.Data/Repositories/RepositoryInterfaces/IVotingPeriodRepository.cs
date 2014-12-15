using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    public interface IVotingPeriodRepository:IBasicRepository<VotingPeriod,int>
    {
        IEnumerable<VotingPeriod> Get(Group group);
    }
}
